# 定义网站的变量，记得按你的实际内容修改
$SiteName = "HJ212Monitor"
$DestinationPath = "C:\my_work\02_web\01_HJ212test"

Write-Host "开始部署到 $DestinationPath ..."

# 1. 停止IIS网站
Write-Host "停止IIS网站: $SiteName"
& "$env:windir\system32\inetsrv\appcmd.exe" stop site /site.name:"$SiteName"

# 2. 清空目标文件夹
Write-Host "清空目标文件夹: $DestinationPath"
if (Test-Path $DestinationPath) {
    Remove-Item -Path "$DestinationPath\*" -Recurse -Force
}

# 3. 复制新文件 (当前目录是流水线的工作目录，执行时就是publish文件夹)
Write-Host "复制新文件..."
Copy-Item -Path ".\publish\*" -Destination $DestinationPath -Recurse -Force

# 4. 启动IIS网站
Write-Host "启动IIS网站: $SiteName"
& "$env:windir\system32\inetsrv\appcmd.exe" start site /site.name:"$SiteName"

Write-Host "部署完成。"