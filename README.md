# 作業七：碰撞偵測與 Prefab｜豚鼠冬日金幣大作戰-Coin Catcher 3D

1151VR-HW7-414262404-李姍霓

課程：1151 虛擬實境遊戲設計

## 一、製作動機與遊戲規則

本次作業以 3D 掉落物收集為主題，透過豚鼠角色接取不同面額的硬幣，練習碰撞偵測、Prefab、隨機生成、UI 更新與遊戲流程管理。美術採粉色冬季主題，搭配像素字體與飄雪特效。玩家以 A／D 或左右方向鍵控制角色，在正式設定的 60 秒內盡可能累積金額。未接住的硬幣掉出畫面後自動刪除。

## 二、硬幣與計分規則

| 項目 | 內容 |
| --- | --- |
| GoldCoin（金幣） | +1000 元；生成權重 10% |
| SilverCoin（銀幣） | +100 元；生成權重 30% |
| CopperCoin（銅幣） | +10 元；生成權重 60% |

![圖 1　冬季主題開始畫面](screenshots/fig-01.jpg)

*圖 1　冬季主題開始畫面*

## 三、場景、角色與 Prefab

建立 3D 場景、Ground、Background、Directional Light 與正交相機。匯入豚鼠與三種硬幣模型，調整大小、位置及材質。Player 使用 Rigidbody（Is Kinematic、關閉重力）與 Collider，沿 X 軸移動並以 Mathf.Clamp 限制範圍。硬幣使用 Trigger Collider，將模型、碰撞器、CoinController 與各自面額保存為 Prefab。

## 四、掉落與隨機產生機制

CoinController 以 Time.deltaTime 控制向下移動與旋轉，低於 destroyY 時呼叫 Destroy。OnTriggerEnter 透過 GetComponentInParent&lt;PlayerController&gt;() 辨識角色，使用 collected 防止重複收集，通知角色計分並刪除硬幣。CoinFactory 透過計時器與 Instantiate 週期性生成物件，Random.Range 決定 X 座標及依權重選擇種類。Interval、Speed、Rate 均可在 Inspector 調整；測試截圖設定為 0.7 秒、速度 4、X 範圍 -8 至 8、生成高度 8。

## 五、UI 與遊戲流程

使用 Canvas 與 TextMeshPro 建立 MoneyText、TimerText、StartPanel、GameOverPanel 及按鈕。GameDirector 接收 PlayerController 的 CollectCoin 通知，透過 AddMoney 更新總金額；倒數歸零後停止 Factory 與角色移動，顯示最終金額。開始與結束畫面以 Time.timeScale 控制暫停，Restart 重新載入場景。最新設計於開始與結束畫面隱藏 Money、Timer，並保留自訂符號前綴。

![圖 2　CoinFactory 與三種 Prefab 的 Inspector 設定](screenshots/fig-02.jpg)

*圖 2　CoinFactory 與三種 Prefab 的 Inspector 設定*

![圖 3　遊戲結束畫面與最終金額顯示](screenshots/fig-03.jpg)

*圖 3　遊戲結束畫面與最終金額顯示*

## 六、音效與冬季特效

AudioManager 管理 BGM、三種收集音效、Start／Restart 按鈕音效及 Game Over 音效；使用 DontDestroyOnLoad 保留背景音樂，避免重新載入場景時中斷，並提供獨立音量設定。收集硬幣時生成 CoinEffect。SnowGroup 包含 SnowDots、Snowflakes、Sparkles 三種 Particle System，使用透明 PNG 材質、隨機分布與 Unscaled 時間，使暫停畫面仍可飄雪。

## 七、額外加分功能

![圖 4　冬季飄雪特效與遊戲進行畫面](screenshots/fig-04.jpg)

*圖 4　冬季飄雪特效與遊戲進行畫面*

![圖 5　硬幣收集與金色粒子特效](screenshots/fig-05.jpg)

*圖 5　硬幣收集與金色粒子特效*

本次專案除了完成作業指定的基本功能，也加入美術設計、音效管理、粒子特效及完整的遊戲介面，提升遊戲的完整性、操作體驗與視覺效果。

| 額外功能 | 實作內容 |
| --- | --- |
| 美術設計 | 採用粉色冬季主題，營造可愛、夢幻的遊戲氛圍。 |
| 自訂角色 | 匯入 3D 豚鼠模型作為玩家控制角色。 |
| 硬幣旋轉 | 三種硬幣在掉落過程中自動旋轉，增加立體感。 |
| 開始畫面 | 建立 StartPanel，包含遊戲名稱、操作說明及開始按鈕。 |
| 結束畫面 | 建立 GameOverPanel，於倒數結束時顯示。 |
| 最終金額 | 使用 FinalMoneyText 顯示玩家最終獲得的總金額。 |
| 重新開始 | 使用 RestartButton 重新載入場景，重置遊戲時間與金額。 |
| 背景音樂 | 從開始畫面持續循環播放，遊戲結束及重新開始時不中斷。 |
| 收集音效 | 金幣、銀幣與銅幣分別播放不同的收集音效。 |
| 按鈕音效 | 按下 Start 或 Restart 時播放互動音效。 |
| 結束音效 | 遊戲結束時播放專屬音效，並提供獨立音量控制。 |
| 粒子特效 | 接住硬幣時觸發金色粒子特效，提供即時視覺回饋。 |
| 冬季飄雪 | 使用三組 Particle System，呈現白色雪點、六角雪花與四角星光。 |
| 粒子貼圖 | 使用生成式 AI 製作三種透明背景 PNG 貼圖，並建立專屬粒子材質。 |
| 持續飄雪機制 | 使用 Unscaled Time，使雪花在開始畫面與遊戲結束時仍能持續飄落。 |
| 自訂字體 | 匯入像素風格字體，搭配特殊符號，建立一致的介面風格。 |
| UI 狀態管理 | 開始與結束畫面隱藏 Money、Timer，僅於遊戲進行中顯示。 |
| 音量管理 | 透過 AudioManager 統一管理背景音樂與各類音效，支援 Inspector 獨立調整音量。 |
| 音樂跨場景保留 | 使用 DontDestroyOnLoad 保留 AudioManager，避免重新載入場景時音樂中斷或重複播放。 |
| 角色移動限制 | 使用 Mathf.Clamp 限制角色移動範圍，避免角色離開遊戲畫面。 |

透過上述額外功能，本次作品不僅完成基本的掉落物收集與計分機制，也整合了完整的遊戲生命週期、音效管理、粒子系統及介面設計，使作品更具互動性與主題特色。

## 八、主要程式架構

| 項目 | 內容 |
| --- | --- |
| PlayerController.cs | 角色移動、範圍限制、收集通知 |
| CoinController.cs | 掉落、旋轉、碰撞、刪除與收集特效 |
| CoinFactory.cs | 定時生成、隨機位置、種類權重及速度 |
| GameDirector.cs | 金額、倒數、開始／結束及重新開始 |
| AudioManager.cs | 背景音樂、音效與音量管理 |

## 九、問題排除與製作心得

### （一）問題排除

| 問題 | 原因或排查方向 | 處理方式 |
| --- | --- | --- |
| 硬幣碰撞未觸發 | 碰撞器、Tag 或角色階層辨識設定 | 檢查 Collider、Rigidbody，改用 GetComponentInParent&lt;PlayerController&gt;() 辨識玩家。 |
| 三種硬幣皆為 1000 元 | Prefab 使用相同的預設 Value | 分別設定金幣 1000、銀幣 100、銅幣 10。 |
| 模型過大或材質異常 | 外部模型比例、貼圖或材質設定不同 | 調整 Scale 與碰撞框；選用顯示正常的硬幣模型。 |
| 開始按鈕無反應／結束畫面未顯示 | 排查按鈕事件、UI 引用與遊戲暫停狀態 | 檢查 On Click()、StartGame()、GameOverPanel 引用及 Time.timeScale。 |
| 收集特效過小 | 粒子尺寸不足 | 調整 Particle System，新增 Effect Scale 參數。 |
| 金額、時間前綴符號消失 | 更新文字時覆蓋原有內容 | 新增自訂 Prefix，並使用 Unicode 編碼儲存腳本。 |
| 背景音樂未播放或重開時中斷 | 播放時機、音源引用及場景重載 | 由 AudioManager 啟動 BGM，使用 DontDestroyOnLoad() 保留音樂物件。 |
| 結束音效過大 | 缺乏獨立音量控制 | 新增 Game Over Volume，透過 Inspector 調整。 |
| 雪花未顯示 | Shape 的 Position 與 Scale 填錯欄位；另排查淡出曲線 | 修正生成範圍，暫時關閉 Color over Lifetime 與 Size over Lifetime 測試。 |
| 雪花太小、顏色偏灰 | 粒子大小與材質對比不足 | 調整 Start Size、材質混合模式與透明度。 |
| 暫停畫面飄雪需求 | 一般粒子時間受 Time.timeScale 影響 | 設定 Delta Time 為 Unscaled。 |
| 開始畫面顯示金額與時間 | UI 未依遊戲狀態切換 | 新增 SetGameUI()，控制 Money 與 Timer 顯示。 |

![圖 6　飄雪特效初期測試](screenshots/fig-06.jpg)

*圖 6　飄雪特效初期測試*

![圖 7　飄雪特效視覺效果調整](screenshots/fig-07.jpg)

*圖 7　飄雪特效視覺效果調整*

### （二）製作心得

本次作業以「Coin Catcher 3D」為主題，製作一款具有粉色冬季風格的豚鼠金幣收集遊戲。透過本次實作，我更加熟悉 Unity 的 3D 場景建立、外部模型匯入、Prefab、碰撞偵測、隨機物件生成，以及 C# 腳本之間的資料傳遞與功能整合。

在程式設計方面，我將角色控制、硬幣掉落、物件產生、遊戲管理及音效管理分別建立為獨立腳本，使程式架構更加清楚，也方便後續修改與除錯。透過 Factory 與 Director 的設計，我進一步了解物件生成、遊戲狀態管理及模組化程式設計的概念。

在美術設計方面，我選擇可愛的豚鼠模型、粉色場景與像素風格字體，並利用生成式 AI 製作透明背景的雪花、雪點及星光貼圖，搭配 Unity Particle System 建立冬季飄雪效果。此外，也加入背景音樂、硬幣收集音效、按鈕音效及遊戲結束音效，讓遊戲具有更完整的視覺與聽覺體驗。

製作過程中，雖然遇到許多程式及物件設定問題，但透過觀察 Console 訊息、檢查 Inspector、調整參數與反覆測試，我逐漸掌握了問題排除的方法，也體會到遊戲開發不只是撰寫程式，更需要整合美術、音效、介面與互動設計。

透過這次作業，我不僅完成課堂要求的基本功能，也嘗試加入多項額外特色，將原本單純的掉落物收集機制發展成具有個人風格的遊戲作品。未來希望能進一步加入難度選擇、最高分紀錄、角色動畫及更多場景，持續提升遊戲的完整度與可玩性。

## 十、執行成果與繳交資訊
本次作品完成 3D 角色控制、三種硬幣隨機生成、碰撞收集、金額累計、60 秒倒數計時及遊戲結束等核心功能，並加入開始畫面、重新開始機制、背景音樂、互動音效與冬季飄雪特效。透過遊戲執行測試與畫面展示，呈現各項功能的整合成果。

| 項目 | 內容 |
| --- | --- |
| GitHub Repository | https://github.com/li07777/1151VR-HW7-414262404-- |
| YouTube 影片 | https://youtu.be/jhhfi4QHj7Y |
