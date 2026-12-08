import { TestBed } from '@angular/core/testing';
import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { describe, it, expect, beforeEach, vi } from 'vitest';
import { OAuthService } from 'angular-oauth2-oidc';
import { xacThucInterceptor } from './xac-thuc.interceptor';
import { environment } from '../../../environments/environment';

describe('xacThucInterceptor', () => {
  let http: HttpClient;
  let httpMock: HttpTestingController;
  let currentToken: string | null;

  beforeEach(() => {
    currentToken = 'jwt-test-token-123';

    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(withInterceptors([xacThucInterceptor])),
        provideHttpClientTesting(),
        {
          provide: OAuthService,
          useValue: {
            getAccessToken: vi.fn(() => currentToken)
          }
        }
      ]
    });

    http = TestBed.inject(HttpClient);
    httpMock = TestBed.inject(HttpTestingController);
  });

  it('nên gắn Authorization Bearer header cho request gọi về Backend API', () => {
    const apiBase = environment.apis.default.url || 'https://localhost:44351';
    http.get(`${apiBase}/api/app/don-hang`).subscribe();

    const req = httpMock.expectOne(`${apiBase}/api/app/don-hang`);
    expect(req.request.headers.get('Authorization')).toBe('Bearer jwt-test-token-123');
    req.flush([]);
  });

  it('nên gắn Authorization Bearer header cho đường dẫn tương đối /api/', () => {
    http.get('/api/app/san-pham').subscribe();

    const req = httpMock.expectOne('/api/app/san-pham');
    expect(req.request.headers.get('Authorization')).toBe('Bearer jwt-test-token-123');
    req.flush([]);
  });

  it('không gắn token khi gọi domain bên ngoài hoặc khi chưa có access token', () => {
    http.get('https://api.external.example/data').subscribe();
    const externalReq = httpMock.expectOne('https://api.external.example/data');
    expect(externalReq.request.headers.has('Authorization')).toBe(false);
    externalReq.flush({});

    currentToken = null;
    http.get('/api/app/cua-hang').subscribe();
    const guestReq = httpMock.expectOne('/api/app/cua-hang');
    expect(guestReq.request.headers.has('Authorization')).toBe(false);
    guestReq.flush([]);
  });
});
