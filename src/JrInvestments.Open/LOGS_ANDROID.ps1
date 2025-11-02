# Script para capturar logs do Android
# Execute este script em um terminal separado ANTES de testar o app

Write-Host "=== LOGS ANDROID - Jr Investments Open ===" -ForegroundColor Cyan
Write-Host ""
Write-Host "Limpando logs antigos..." -ForegroundColor Yellow
adb logcat -c

Write-Host "Capturando logs filtrados..." -ForegroundColor Green
Write-Host "Pressione Ctrl+C para parar" -ForegroundColor Yellow
Write-Host ""

# Filtra logs relevantes
adb logcat | Select-String -Pattern "JrInvestments|GoogleSign|Auth|Exception|Error" -CaseSensitive:$false

