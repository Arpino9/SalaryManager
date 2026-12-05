param([string]$BaseUrl = 'http://localhost:5099')
$ErrorActionPreference = 'Stop'
$cases = @{
    '2026-11' = @('380,500', '56,300', '324,200', '基本給', '年末調整他', '-1,000', '-10,000', '検証用の架空データを表示しています', '参照DB：')
    '2026-12' = @('給与明細はありません')
    '2026-10' = @('0 円')
    '2026-09' = @('-1,000')
    'invalid' = @('年月を正しく指定')
}
foreach ($month in $cases.Keys) {
    $response = Invoke-WebRequest -UseBasicParsing "$BaseUrl/?month=$month"
    $html = [System.Net.WebUtility]::HtmlDecode($response.Content)
    foreach ($expected in $cases[$month]) {
        if (!$html.Contains($expected)) { throw "$month : expected text missing: $expected" }
    }
    Write-Output "PASS HTTP $month ($($response.StatusCode))"
}
