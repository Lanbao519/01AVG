# 雨停之前

在龍門廢棄車站，德克薩斯與拉普蘭德收到一份寫給「明天的我」的包裹。

## 執行

使用 Unity 6000.1.7f1 開啟專案，載入 `Assets/AVG/RainStation.unity` 後按 Play。選單 **AVG → Build Rain Station (Windows)** 會輸出到 `Builds/RainStation`。請打包整個遊戲目錄，保留 EXE 旁的資料夾與 DLL。

本版由 `Assets/AVG/RainStation.cs` 控制。原 UTAGE 場景 `Assets/AVG/AVG.unity` 和範例試算表保留，與本版各自獨立。編輯本版劇情請修改 `Assets/AVG/Resources/Rain/Story.txt`，使用 UTF-8。每行的第一段為說話者與表情（T01–T10、L01–L10）或旁白 N。三個問號開頭的選項連到星號標籤，大於號指向會合點。V 加上從零算起的行號，對應所有 118 句對話及旁白。選項和控制指令不配音，修改台詞後也需更新音檔。

## 操作

點擊開始遊戲，滑鼠左鍵、空白鍵或 Enter 推進。選項可按 1、2、3。Esc 回到首頁並放棄當前進度。按 R 重播當前語音。右上角可切換聲音。三個回答會改變當下的對話和終幕題字，之後共用末班車事件。

## Windows 獨立版

在 Windows PowerShell 於專案根目錄執行 `./BuildPreview.ps1`。這個版本用 .NET Framework 和相同的故事與 C# 流程，Unity 授權尚未啟用時也能測試。以 --test 啟動時，請在輸出資料夾內執行，會在上一層產生路線紀錄與畫面。

角色圖與開場劇情來自所提供的期末素材。新增車站事件、背景與音樂，全篇採用 Windows 五種合成聲線。角色改用依原圖重繪的 TexasHD 和 LapplandHD 透明圖集，各六個表情，由 SpriteCell 對應原本的編號。公開專案前請確認角色素材及 UTAGE 套件的分享權限。

