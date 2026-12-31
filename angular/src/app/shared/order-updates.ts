import { DestroyRef, inject, PLATFORM_ID } from '@angular/core';
import { isPlatformBrowser } from '@angular/common';
import { OAuthService } from 'angular-oauth2-oidc';
import { Subject, debounceTime } from 'rxjs';
import { environment } from '../../environments/environment';

export function watchOrders(refresh: () => void): void {
  const oauth = inject(OAuthService, { optional: true });
  const destroy = inject(DestroyRef);
  if (!isPlatformBrowser(inject(PLATFORM_ID)) || !oauth?.events) return;
  const changes = new Subject<void>();
  const view = changes.pipe(debounceTime(300)).subscribe(refresh);
  let dispose: (() => void) | undefined;
  let generation = 0;
  async function start(): Promise<void> {
    const current = ++generation;
    dispose?.();
    if (!oauth?.hasValidAccessToken()) return;
    const { HubConnectionBuilder, HttpTransportType } = await import('@microsoft/signalr');
    if (generation !== current) return;
    // Long polling keeps the bearer token in the Authorization header.
    const connection = new HubConnectionBuilder()
      .withUrl((environment.apis.default.url || 'https://localhost:44351') + '/hubs/orders', {
        transport: HttpTransportType.LongPolling, accessTokenFactory: () => oauth.getAccessToken()
      }).withAutomaticReconnect().build();
    let retry: ReturnType<typeof setTimeout> | undefined;
    const schedule = () => {
      if (generation === current && !retry) retry = setTimeout(() => void start(), 15000);
    };
    dispose = () => { clearTimeout(retry); void connection.stop(); };
    connection.on('OrdersChanged', () => changes.next());
    connection.onreconnected(() => changes.next());
    connection.onclose(schedule);
    try {
      await connection.start();
      if (generation === current) changes.next();
    } catch { schedule(); }
  }
  const tokens = oauth.events.subscribe(event => {
    if (event.type === 'token_received' || event.type === 'logout') void start();
  });
  destroy.onDestroy(() => { generation++; dispose?.(); tokens.unsubscribe(); view.unsubscribe(); });
  void start();
}
