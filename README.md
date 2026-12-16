# Probably Stolen 正體中文（台灣）模組

《Probably Stolen》正式版的正體中文化模組，使用遊戲官方的模組系統，可從 Steam 工作坊訂閱。
以官方簡體中文為底本，依台灣用語與語感改寫遊戲文字，並把中文字型換成繁中字型。

- 語言選單裡的「Simplified Chinese」會改成「正體中文」，選了就顯示本模組的譯文。
- 其他模組新增的簡體中文文字，在顯示前也會自動轉成正體，不必等那些模組出繁中版。
- 不修改任何遊戲檔與存檔，停用模組就回到原版。
- 試玩版用的安裝程式在 [`demo` 分支](../../tree/demo)與 [v1.1.0](../../releases/tag/v1.1.0)，正式版請用本模組。

![主選單](docs/main-menu.png)

### 改寫前後對照

| 操作提示（上：原版簡體／下：本模組） | 導師筆記（左：本模組／右：原版簡體） |
|---|---|
| ![操作提示對照](docs/compare-controls.png) | ![導師筆記對照](docs/compare-mentor-note.png) |

| 香菸真偽鑑定手冊（左：原版簡體／右：本模組） | 房租提醒（上：原版簡體／下：本模組） |
|---|---|
| ![鑑定手冊對照](docs/compare-cigarette-manual.png) | ![房租提醒對照](docs/compare-rent.png) |

## 安裝

### Steam 工作坊（建議）

1. 在[工作坊](https://steamcommunity.com/sharedfiles/filedetails/?id=3829248318)訂閱本模組，啟動遊戲。
2. 在主選單的「改裝件」（Mods）畫面啟用「Traditional Chinese (Taiwan)」，再重新啟動遊戲。
3. 在主選單右上角的語言選單選「正體中文」。

### 手動安裝

1. 到 [Releases](../../releases) 下載 `seacucu.zh-tw.zip`。
2. 關閉遊戲，把壓縮檔裡的 `seacucu.zh-tw` 資料夾解壓縮到遊戲資料夾的 `Mods` 底下（變成 `Mods\seacucu.zh-tw\manifest.xml`）。
   遊戲資料夾：Steam 遊戲庫 → 在遊戲上按右鍵 → 管理 → 瀏覽本機檔案。
3. 照上面的第 2、3 步啟用並選擇語言。

更新時先刪掉舊的 `Mods\seacucu.zh-tw` 資料夾再解壓縮。

### 注意

- 請停用其他中文翻譯模組，同時啟用會互相干擾。
- 遊戲更新後原文有變動的句子不會顯示過時的譯文，而是把遊戲原本的簡體中文自動轉成正體，等本模組更新後再換成精校譯文。
- 簡體護欄：任何即將顯示在畫面上的簡體字（還沒翻譯的新文字、程式組出來的文字、舊存檔內容、其他模組的文字）都會在顯示前用 OpenCC 轉成正體。精校譯文不會被改動，建置時會驗證這一點。
- **建議開新檔遊玩。** 遊戲會把物品名稱、帳單、客人、新聞等文字在產生當下存進存檔。用簡體中文玩過的舊存檔，這些既有內容只會自動轉成正體，不是精校譯文；之後新產生的內容才是精校譯文。

## 譯文進度

| 來源 | 條數 | 狀態 |
|---|---|---|
| 試玩版譯文（原文未變） | 5,288 | 已逐條潤飾 |
| 正式版新增或修改 | 1,393 | 已逐條潤飾 |

歡迎在 [Issues](../../issues) 回報不順或錯誤的譯文。

## 字型

| 用途 | 原字型 | 替換為 |
|---|---|---|
| 內文 | Noto Sans SC | [源樣黑體 GenYo Gothic 2 TW](https://github.com/ButTaiwan/genyog-font) Medium（ButTaiwan），字距 +0.037 em，行距沿用西文 Noto Sans；遊戲給的字級低於 16 px（1080p）時，在文字框容得下的範圍內放大到 16 px |
| 標題 | WDXL Lubrifont SC | [WDXL Lubrifont TC](https://fonts.google.com/specimen/WDXL+Lubrifont+TC)，在文字框容得下的範圍內最多放大 1.1 倍 |
| 手寫 | Ma Shan Zheng | [清松手寫體 5](https://github.com/jasonhandwriting/JasonHandwriting)（行楷，變動寬版 5p；游清松以原子筆手寫）。英文字母與數字已從字型檔移除（`tools/subset-handwriting.py`），改由遊戲原本的 Caveat 顯示 |

三套字型皆以 SIL Open Font License 1.1 授權，授權全文見 `mod/fonts/OFL-*.txt`。

## 開發

運作方式、建置與發佈流程見 [DEVELOPMENT.md](DEVELOPMENT.md)。

## 授權

- 程式碼：MIT License（見 `LICENSE`）
- 字型：SIL Open Font License 1.1
- 譯文（`mod/data/strings.json`）：改寫自遊戲官方文本，遊戲內容版權屬 Questing Goose Studio 所有。

本專案為非官方玩家自製模組，與開發商、發行商無關。
