# Stylist（繁中服移植版）

檢查套裝有沒有可以升級的裝備，並以一個指令完成更新。它會直接修改你的套裝。

這是 [NightmareXIV/Stylist](https://github.com/NightmareXIV/Stylist) 的非官方移植版，供繁體中文版 FFXIV 使用。所有插件的安裝方式和說明請看[插件總覽](https://github.com/lilasrepo/DalamudPlugins#readme)。

## 功能

- 一次更新全部套裝，或只更新某一類職業
- 可以使用背包裡的裝備
- 進入特定區域時提醒可以升級

## 安裝

1. 在遊戲內輸入 `/xlsettings`，切到「實驗性功能」分頁。
2. 在「自訂插件存放庫」貼上下面的網址，按 **+**，再儲存。

   ```
   https://raw.githubusercontent.com/lilasrepo/DalamudPlugins/main/pluginmaster.json
   ```

3. 輸入 `/xlplugins`，搜尋 **Stylist** 並安裝。

## 使用方式

輸入 `/stylist` 開啟設定，確認後用 `/stylist all` 更新全部套裝。

| 指令 | 說明 |
|---|---|
| `/stylist` | 開啟設定 |
| `/stylist all` | 更新全部套裝 |
| `/stylist tank` | 只更新坦克（另有 `healer`、`dps`、`melee`、`ranged`、`magic`） |
| `/stylist crafter` | 只更新製作職業 |
| `/stylist gatherer` | 只更新採集職業 |

## 問題回報

請到 [DalamudPlugins 的 Issues](https://github.com/lilasrepo/DalamudPlugins/issues) 回報，**不要回報給原作者**。

## 原作者與授權

- 原作者：NightmareXIV
- 原始 repo：[NightmareXIV/Stylist](https://github.com/NightmareXIV/Stylist)
- 授權依原始 repo 為準，著作權屬於原作者。
- 使用第三方插件可能違反遊戲規範，請自行評估並承擔風險。

---

**English**: Unofficial port of [NightmareXIV/Stylist](https://github.com/NightmareXIV/Stylist) for the Traditional Chinese FFXIV client. All original work belongs to its authors. Please report problems with this port [here](https://github.com/lilasrepo/DalamudPlugins/issues), not to the original authors.
