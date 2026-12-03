# SQL Rename is a T-SQL identifier renamer for SSMS and VS Code.
# Copyright (C) 2026 Jacob Hayes.
#
# This program is free software: you can redistribute it and/or modify
# it under the terms of the GNU General Public License as published by
# the Free Software Foundation, either version 3 of the License, or
# (at your option) any later version.
#
# This program is distributed in the hope that it will be useful,
# but WITHOUT ANY WARRANTY; without even the implied warranty of
# MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
# GNU General Public License for more details.
#
# You should have received a copy of the GNU General Public License
# along with this program.  If not, see <https://www.gnu.org/licenses/>.

Add-Type -AssemblyName System.Drawing

$iconPath = Join-Path $PSScriptRoot '..\assets\icon.png'
$iconDirectory = Split-Path $iconPath -Parent
New-Item -ItemType Directory -Path $iconDirectory -Force | Out-Null

$bitmap = [System.Drawing.Bitmap]::new(256, 256)
$graphics = [System.Drawing.Graphics]::FromImage($bitmap)
$graphics.SmoothingMode = [System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$graphics.Clear([System.Drawing.Color]::Transparent)

$tile = [System.Drawing.Drawing2D.GraphicsPath]::new()
$tile.AddArc(8, 8, 48, 48, 180, 90)
$tile.AddArc(200, 8, 48, 48, 270, 90)
$tile.AddArc(200, 200, 48, 48, 0, 90)
$tile.AddArc(8, 200, 48, 48, 90, 90)
$tile.CloseFigure()

$background = [System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml('#14232E'))
$border = [System.Drawing.Pen]::new([System.Drawing.ColorTranslator]::FromHtml('#63D6CB'), 4)
$mark = [System.Drawing.Pen]::new([System.Drawing.ColorTranslator]::FromHtml('#63D6CB'), 16)
$action = [System.Drawing.Pen]::new([System.Drawing.ColorTranslator]::FromHtml('#F2AE6B'), 16)
$mark.StartCap = $mark.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$action.StartCap = $action.EndCap = [System.Drawing.Drawing2D.LineCap]::Round
$mark.LineJoin = $action.LineJoin = [System.Drawing.Drawing2D.LineJoin]::Round

try {
    $graphics.FillPath($background, $tile)
    $graphics.DrawPath($border, $tile)
    $graphics.DrawLine($mark, 63, 68, 63, 188)
    $graphics.DrawLine($mark, 123, 68, 123, 188)
    $graphics.DrawLine($mark, 63, 128, 123, 128)
    $graphics.DrawLine($action, 153, 128, 202, 128)
    $graphics.DrawLines($action, [System.Drawing.Point[]]@(
        [System.Drawing.Point]::new(184, 108),
        [System.Drawing.Point]::new(204, 128),
        [System.Drawing.Point]::new(184, 148)
    ))
    $bitmap.Save($iconPath, [System.Drawing.Imaging.ImageFormat]::Png)
}
finally {
    $action.Dispose()
    $mark.Dispose()
    $border.Dispose()
    $background.Dispose()
    $tile.Dispose()
    $graphics.Dispose()
    $bitmap.Dispose()
}
