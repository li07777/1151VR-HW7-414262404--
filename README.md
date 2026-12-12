# 1151VR-HW7-414262404-李姍霓
## Coin Catcher 3D｜豚鼠冬日金幣大作戰

## 一、專案基本資料

| 項目 | 內容 |
| --- | --- |
| 課程 | 1151 虛擬實境遊戲設計 |
| 作業 | HW7 |
| 班級／姓名 | 資工二乙／李姍霓 |
| 學號 | 414262404 |
| 遊戲名稱 | Coin Catcher 3D｜豚鼠冬日金幣大作戰 |
| 開發工具 | Unity 6.6（6000.6.2f1）、C#、Visual Studio、GitHub |

## 二、製作動機與遊戲規則

本次作業以 3D 掉落物收集為主題，透過豚鼠角色接取不同面額的硬幣，練習碰撞偵測、Prefab、隨機生成、UI 更新與遊戲流程管理。美術採粉色冬季主題，搭配像素字體與飄雪特效。玩家以 A／D 或左右方向鍵控制角色，在正式設定的 60 秒內盡可能累積金額。未接住的硬幣掉出畫面後自動刪除。

## 三、硬幣與計分規則

| 項目 | 內容 |
| --- | --- |
| GoldCoin（金幣） | +1000 元；生成權重 10 |
| SilverCoin（銀幣） | +100 元；生成權重 30 |
| CopperCoin（銅幣） | +10 元；生成權重 60 |

## 四、場景、角色與 Prefab

建立 3D 場景、Ground、Background、Directional Light 與正交相機。匯入豚鼠與三種硬幣模型，調整大小、位置及材質。Player 使用 Rigidbody（Is Kinematic、關閉重力）與 Collider，沿 X 軸移動並以 Mathf.Clamp 限制範圍。硬幣使用 Trigger Collider，將模型、碰撞器、CoinController 與各自面額保存為 Prefab。

## 五、掉落與隨機產生機制

CoinController 以 Time.deltaTime 控制向下移動與旋轉，低於 destroyY 時呼叫 Destroy。OnTriggerEnter 透過 GetComponentInParent<PlayerController>() 辨識角色，使用 collected 防止重複收集，通知角色計分並刪除硬幣。CoinFactory 透過計時器與 Instantiate 週期性生成物件，Random.Range 決定 X 座標及依權重選擇種類。Interval、Speed、Rate 均可在 Inspector 調整；測試截圖設定為 0.7 秒、速度 4、X 範圍 -8 至 8、生成高度 8。

## 六、UI 與遊戲流程

使用 Canvas 與 TextMeshPro 建立 MoneyText、TimerText、StartPanel、GameOverPanel 及按鈕。GameDirector 接收 PlayerController 的 CollectCoin 通知，透過 AddMoney 更新總金額；倒數歸零後停止 Factory 與角色移動，顯示最終金額。開始與結束畫面以 Time.timeScale 控制暫停，Restart 重新載入場景。最新設計於開始與結束畫面隱藏 Money、Timer，並保留自訂符號前綴。

## 七、音效與冬季特效

AudioManager 管理 BGM、三種收集音效、Start／Restart 按鈕音效及 Game Over 音效；使用 DontDestroyOnLoad 保留背景音樂，避免重新載入場景時中斷，並提供獨立音量設定。收集硬幣時生成 CoinEffect。SnowGroup 包含 SnowDots、Snowflakes、Sparkles 三種 Particle System，使用透明 PNG 材質、隨機分布與 Unscaled 時間，使暫停畫面仍可飄雪。

## 八、主要程式架構

| 項目 | 內容 |
| --- | --- |
| PlayerController.cs | 角色移動、範圍限制、收集通知 |
| CoinController.cs | 掉落、旋轉、碰撞、刪除與收集特效 |
| CoinFactory.cs | 定時生成、隨機位置、種類權重及速度 |
| GameDirector.cs | 金額、倒數、開始／結束及重新開始 |
| AudioManager.cs | 背景音樂、音效與音量管理 |

## 九、問題排除與製作心得

製作過程中曾遇到碰撞沒有觸發、三種硬幣面額皆為 1000，以及雪花未顯示等問題。透過檢查 Collider、Rigidbody、Prefab Value，以及修正 Particle System 的 Shape Position 與 Scale，逐步完成遊戲功能。這次實作讓我理解不同腳本之間的通知關係，也熟悉了 Prefab 重複利用、Inspector 參數調整及 UI 狀態管理。

## 十、執行成果與繳交資訊

開發截圖已展示開始畫面、飄雪、硬幣生成與金額更新。正式繳交前需確認 Game Time 為 60 秒、三種面額正確、倒數結束停止遊戲、Game Over 與 Restart 正常，以及最新音效設定。另需確認公開素材授權、上傳 Unity 專案與 README、邀請老師及提供可觀看的影片連結。

| 項目 | 內容 |
| --- | --- |
| GitHub Repository | 待填入實際連結 |
| YouTube 影片 | 待填入實際連結 |
| Repository 名稱 | 1151VR-HW7-414262404-李姍霓 |
| Visibility／.gitignore | Public／Unity |
| 共享信箱 | cchu.fju@gmail.com |

### 專案截圖

![圖 1　冬季主題開始畫面（開發測試版，時間暫設 5 秒）](screenshots/start.jpg)
圖 1　冬季主題開始畫面（開發測試版，時間暫設 5 秒）

![圖 2　硬幣掉落、收集特效及金額更新（開發測試版）](screenshots/game.jpg)
圖 2　硬幣掉落、收集特效及金額更新（開發測試版）

![圖 3　CoinFactory 與三種 Prefab 的 Inspector 設定](screenshots/factory.jpg)
圖 3　CoinFactory 與三種 Prefab 的 Inspector 設定

> 正式 Game Over 截圖待補；上述圖片為開發過程實際截圖。
