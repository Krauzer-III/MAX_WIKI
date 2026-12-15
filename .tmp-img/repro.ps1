$ErrorActionPreference = 'Stop'
$admin = 'http://127.0.0.1:5081'

function Get-AntiForgeryToken([string]$html) {
    $match = [regex]::Match($html, 'name="__RequestVerificationToken"[^>]*value="([^"]+)"')
    if ($match.Success) { return $match.Groups[1].Value }
    return [regex]::Match($html, 'value="([^"]+)"[^>]*name="__RequestVerificationToken"').Groups[1].Value
}
function Enc([string]$value) { return [System.Net.WebUtility]::UrlEncode($value) }

$session = New-Object Microsoft.PowerShell.Commands.WebRequestSession
$loginPage = Invoke-WebRequest -Uri "$admin/Account/Login" -WebSession $session -UseBasicParsing
$token = Get-AntiForgeryToken $loginPage.Content
$body = "Login=" + (Enc 'Мудрый_МАКС') + "&Password=" + (Enc 'МАКС_яхочуоттебядетей100500') + "&__RequestVerificationToken=" + (Enc $token)
Invoke-WebRequest -Uri "$admin/Account/Login" -Method Post -Body $body -ContentType 'application/x-www-form-urlencoded' -WebSession $session -UseBasicParsing | Out-Null
Write-Output 'logged in'

$createPage = Invoke-WebRequest -Uri "$admin/Articles/Create" -WebSession $session -UseBasicParsing
$csrf = Get-AntiForgeryToken $createPage.Content

foreach ($sizeMb in @(1, 5)) {
    $base64Length = $sizeMb * 1024 * 1024
    $payload = 'A' * $base64Length
    $html = '<p>Тест картинки</p><p><img src="data:image/png;base64,' + $payload + '"></p>'

    $form = @{
        Title = "Тест изображения $sizeMb МБ"
        Tags = 'тест, картинка'
        HtmlContent = $html
        __RequestVerificationToken = $csrf
    }
    $encoded = ($form.GetEnumerator() | ForEach-Object { "$($_.Key)=$(Enc ([string]$_.Value))" }) -join '&'

    $sw = [System.Diagnostics.Stopwatch]::StartNew()
    try {
        $resp = Invoke-WebRequest -Uri "$admin/Articles/Create" -Method Post -Body $encoded `
            -ContentType 'application/x-www-form-urlencoded' -WebSession $session -UseBasicParsing -TimeoutSec 180
        $sw.Stop()
        Write-Output ("[{0} МБ] HTTP {1} за {2} мс" -f $sizeMb, $resp.StatusCode, $sw.ElapsedMilliseconds)
    } catch {
        $sw.Stop()
        $status = $null
        if ($_.Exception.Response) { $status = [int]$_.Exception.Response.StatusCode }
        Write-Output ("[{0} МБ] ОШИБКА HTTP {1} за {2} мс: {3}" -f $sizeMb, $status, $sw.ElapsedMilliseconds, $_.Exception.Message)
    }

    # обновляем токен на случай перегенерации
    $page = Invoke-WebRequest -Uri "$admin/Articles/Create" -WebSession $session -UseBasicParsing
    $csrf = Get-AntiForgeryToken $page.Content
}

