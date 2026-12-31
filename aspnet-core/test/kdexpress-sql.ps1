param([string]$Server = '.\SQLEXPRESS', [string]$Database = 'testtttt88')
$ErrorActionPreference = 'Stop'
$config = [System.Data.SqlClient.SqlConnectionStringBuilder]::new()
$config['Data Source'] = $Server
$config['Initial Catalog'] = $Database
$config['Integrated Security'] = $true
$config['TrustServerCertificate'] = $true
$config['Pooling'] = $false
$first = [System.Data.SqlClient.SqlConnection]::new($config.ConnectionString)
$second = [System.Data.SqlClient.SqlConnection]::new($config.ConnectionString)
# Global temporary tables live only until the test connections close.
$suffix = [Guid]::NewGuid().ToString('N')
$entries = "##KdJournal_$suffix"
$balance = "##KdBalance_$suffix"
function New-KdSqlCommand($Connection, [string]$Query) {
    $cmd = $Connection.CreateCommand()
    $cmd.CommandText = $Query
    $cmd.CommandTimeout = 15
    return $cmd
}
try {
    $first.Open()
    $second.Open()
    $setup = New-KdSqlCommand $first @"
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes i
    WHERE i.object_id=OBJECT_ID('dbo.AppButToanVanChuyen') AND i.is_unique=1
      AND i.is_disabled=0 AND i.has_filter=0
      AND INDEX_COL('dbo.AppButToanVanChuyen',i.index_id,1)='DonHangId'
      AND INDEX_COL('dbo.AppButToanVanChuyen',i.index_id,2)='Khoa'
      AND INDEX_COL('dbo.AppButToanVanChuyen',i.index_id,3) IS NULL
) THROW 50000, 'Missing ledger key', 1;
SELECT TOP (0) DonHangId, Khoa, TienShop INTO $entries FROM dbo.AppButToanVanChuyen;
CREATE UNIQUE INDEX IX_KdTest ON $entries(DonHangId,Khoa);
CREATE TABLE $balance (Amount decimal(18,2) NOT NULL);
INSERT INTO $balance VALUES(0);
"@
    [void]$setup.ExecuteNonQuery()
    $id = [Guid]::NewGuid()
    $pay = "INSERT INTO $entries VALUES ('$id','PAY',950000); UPDATE $balance SET Amount=Amount+950000;"
    [void](New-KdSqlCommand $first "SET XACT_ABORT ON; BEGIN TRAN; $pay").ExecuteNonQuery()
    $racer = New-KdSqlCommand $second "SET XACT_ABORT ON; BEGIN TRAN; $pay COMMIT;"
    $pending = $racer.ExecuteNonQueryAsync()
    Start-Sleep -Milliseconds 250
    if ($pending.IsCompleted) { throw 'Competing payment did not wait for the open transaction' }
    [void](New-KdSqlCommand $first 'COMMIT;').ExecuteNonQuery()
    try {
        [void]$pending.GetAwaiter().GetResult()
        throw 'Duplicate payment succeeded'
    } catch {
        $reason = $_.Exception.GetBaseException()
        if ($reason.Number -notin 2601,2627) { throw }
    }
    $fault = New-KdSqlCommand $first @"
BEGIN TRY
  BEGIN TRAN;
  UPDATE $balance SET Amount=Amount-950000;
  INSERT INTO $entries VALUES ('$id','REFUND',-950000);
  THROW 50001, 'Simulated failure', 1;
END TRY
BEGIN CATCH
  IF @@TRANCOUNT>0 ROLLBACK;
  IF ERROR_NUMBER()<>50001 THROW;
END CATCH;
IF (SELECT COUNT(*) FROM $entries)<>1 OR (SELECT Amount FROM $balance)<>950000
    THROW 50002, 'Balance or journal mismatch', 1;
"@
    [void]$fault.ExecuteNonQuery()
    Write-Output 'PASS - one PAY, duplicate rejected, failed refund rolled back, balance 950000'
} finally {
    $second.Dispose()
    $first.Dispose()
}
