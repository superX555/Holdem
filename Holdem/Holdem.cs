using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Media; // 引入音效命名空間
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Holdem
{
    public partial class frmPoker : Form
    {
        #region 欄位

        PictureBox[][] pic = new PictureBox[2][];
        PictureBox[] picCommunity = new PictureBox[5];
        int[] allPoker = new int[52];
        int deckTop = 0;
        int[][] playerPoker = new int[2][];
        int[] communityPoker = new int[5];

        // 資金
        long[] stack = new long[2];          // 每位玩家的籌碼
        long pot = 0;                        // 底池
        long[] betInRound = new long[2];     // 本輪各玩家已下注金額
        long currentBet = 0;                 // 本輪目前最高注
        long smallBlind = 100;               // 小盲注（可自訂）
        long bigBlind = 200;                 // 大盲注

        // 遊戲狀態
        int gameStage = 0;     // 0=未開始 1=PreFlop 2=Flop 3=Turn 4=River 5=結算
        int dealerPos = 0;     // 莊家位置（0或1），每局輪換
        bool[] folded = new bool[2];  // 是否棄牌
        bool[] allIn = new bool[2];   // 是否全押
        int actionPlayer = 0;  // 目前輪到誰行動（0=玩家, 1=AI）

        #endregion

        public frmPoker()
        {
            InitializeComponent();
            InitializePoker();
            stack[0] = 10000;
            stack[1] = 10000;
            UpdateMoneyDisplay();
            SetActionButtons(false);
            btnNewGame.Enabled = true;
        }

        #region 初始化與排版

        private void InitializePoker()
        {
            Image sampleImg = GetImage("back");
            int cardW = sampleImg != null ? sampleImg.Width : 73;

            for (int i = 0; i < 5; i++)
            {
                picCommunity[i] = new PictureBox();
                picCommunity[i].Image = GetImage("back");
                picCommunity[i].SizeMode = PictureBoxSizeMode.AutoSize;
                picCommunity[i].Top = 30;
                picCommunity[i].Left = 10 + i * (cardW + 10);
                picCommunity[i].Visible = true;
                this.grpCommunity.Controls.Add(picCommunity[i]);
            }

            for (int p = 0; p < 2; p++)
            {
                pic[p] = new PictureBox[2];
                playerPoker[p] = new int[2];
                for (int c = 0; c < 2; c++)
                {
                    pic[p][c] = new PictureBox();
                    pic[p][c].Image = GetImage("back");
                    pic[p][c].SizeMode = PictureBoxSizeMode.AutoSize;
                    pic[p][c].Visible = true;
                    this.grpPoker.Controls.Add(pic[p][c]);
                }
            }

            ArrangePlayerPics();
        }

        private void ArrangePlayerPics()
        {
            Image sampleImg = GetImage("back");
            int cardW = sampleImg != null ? sampleImg.Width : 73;
            int cardH = 25;

            for (int p = 0; p < 2; p++)
                for (int c = 0; c < 2; c++)
                {
                    pic[p][c].Top = cardH;
                    pic[p][c].Left = 10 + p * (cardW * 2 + 60) + c * (cardW + 5);
                }
        }

        #endregion

        #region 圖片

        private Image GetImage(string name)
        {
            string resourceName = $"Holdem.{name}.png";
            var stream = System.Reflection.Assembly.GetExecutingAssembly()
                               .GetManifestResourceStream(resourceName);
            if (stream == null) return null;
            return Image.FromStream(stream);
        }

        private Image GetImage(int num) => GetImage($"pic{num}");

        #endregion

        #region 牌堆與音效機制

        private void Shuffle()
        {
            Random rand = new Random();
            for (int i = 0; i < 1000; i++)
            {
                int r = rand.Next(52);
                int temp = allPoker[r];
                allPoker[r] = allPoker[0];
                allPoker[0] = temp;
            }
        }

        private int DealOne() => allPoker[deckTop++];

        // 播放精緻的洗牌電子音效，並搭配卡牌閃爍動畫
        private async Task PlayShuffleSoundAndAnimAsync()
        {
            Random rand = new Random();
            // 模擬洗牌時牌面亂跳的精緻視覺效果
            for (int i = 0; i < 6; i++)
            {
                // 隨機閃爍手牌與公共牌，營造洗牌感
                pic[0][0].Image = GetImage(rand.Next(1, 53));
                pic[0][1].Image = GetImage(rand.Next(1, 53));
                picCommunity[0].Image = GetImage(rand.Next(1, 53));
                picCommunity[2].Image = GetImage(rand.Next(1, 53));
                picCommunity[4].Image = GetImage(rand.Next(1, 53));

                // 發出由低到高的洗牌切牌音效 (頻率, 毫秒)
                Console.Beep(600 + (i * 120), 60);

                await Task.Delay(70);
            }

            // 恢復蓋牌狀態
            pic[0][0].Image = GetImage("back");
            pic[0][1].Image = GetImage("back");
            ShowCommunityCards(0);
        }

        // 播放標準的開牌/點擊提示音（已修正 SystemSounds 未包含 Vanish 的定義問題）
        private void PlayClickSound()
        {
            try
            {
                // 使用 Windows 內建的 Question 音效（通常是輕透清脆的叮噹聲）
                SystemSounds.Question.Play();
            }
            catch
            {
                // 如果系統音效不支援，則使用高頻短音模擬清脆發牌聲
                Console.Beep(1200, 50);
            }
        }

        // 播放結算時的高級音效
        private void PlayShowdownSound()
        {
            try
            {
                SystemSounds.Asterisk.Play();
            }
            catch
            {
                Console.Beep(1000, 150);
                Console.Beep(1300, 200);
            }
        }

        #endregion

        #region 畫面更新

        private void UpdateMoneyDisplay()
        {
            lblPlayerStack.Text = $"你的籌碼：{stack[0]}";
            lblAIStack.Text = $"AI 籌碼：{stack[1]}";
            lblPot.Text = $"總底池 POT：{pot}";
            lblBlind.Text = $"小盲：{smallBlind}  大盲：{bigBlind}";
            lblPlayerBet.Text = $"你本輪下注：{betInRound[0]}";
            lblAIBet.Text = $"AI 本輪下注：{betInRound[1]}";
        }

        private void ShowPlayerCards()
        {
            pic[0][0].Image = GetImage(playerPoker[0][0] + 1);
            pic[0][1].Image = GetImage(playerPoker[0][1] + 1);
            pic[1][0].Image = GetImage("back");
            pic[1][1].Image = GetImage("back");
        }

        private void ShowCommunityCards(int count)
        {
            for (int i = 0; i < 5; i++)
                picCommunity[i].Image = i < count ? GetImage(communityPoker[i] + 1) : GetImage("back");
        }

        private void SetActionButtons(bool enabled)
        {
            btnCall.Enabled = enabled;
            btnRaise.Enabled = enabled;
            btnCheck.Enabled = enabled;
            btnFold.Enabled = enabled;
            btnAllIn.Enabled = enabled;

            if (enabled) UpdateActionButtons();
        }

        private void UpdateActionButtons()
        {
            long toCall = currentBet - betInRound[0];
            btnCheck.Enabled = (toCall == 0);
            btnCall.Enabled = (toCall > 0 && stack[0] > 0 && !allIn[0]);
            btnCall.Text = toCall > 0 ? $"跟注 {toCall}" : "跟注";
            btnRaise.Enabled = (stack[0] > toCall && !allIn[0]);
            btnFold.Enabled = true;
            btnAllIn.Enabled = (stack[0] > 0 && !allIn[0]);
        }

        #endregion

        #region 遊戲流程

        private async void StartNewGame()
        {
            if (stack[0] <= 0 || stack[1] <= 0)
            {
                string winner = stack[0] <= 0 ? "AI" : "你";
                lblResult.Text = $"遊戲結束！{winner} 贏得全部籌碼！";
                btnNewGame.Enabled = true;
                stack[0] = 10000;
                stack[1] = 10000;
                return;
            }

            // 重置狀態
            pot = 0;
            betInRound[0] = 0;
            betInRound[1] = 0;
            currentBet = 0;
            folded[0] = false;
            folded[1] = false;
            allIn[0] = false;
            allIn[1] = false;
            gameStage = 1;
            lblResult.Text = "";

            // 執行洗牌音效與視覺閃爍動畫
            await PlayShuffleSoundAndAnimAsync();

            // 洗牌計算
            for (int i = 0; i < 52; i++) allPoker[i] = i;
            Shuffle();
            deckTop = 0;

            // 發底牌
            for (int c = 0; c < 2; c++)
                for (int p = 0; p < 2; p++)
                    playerPoker[p][c] = DealOne();

            // 發公共牌（預先抽出）
            for (int i = 0; i < 5; i++)
                communityPoker[i] = DealOne();

            // 顯示底牌（公共牌蓋牌）
            ShowPlayerCards();
            ShowCommunityCards(0);

            // 下盲注
            PostBlinds();
        }

        private void PostBlinds()
        {
            int smallPos = dealerPos;       // 小盲位置
            int bigPos = 1 - dealerPos;   // 大盲位置

            long sb = Math.Min(smallBlind, stack[smallPos]);
            long bb = Math.Min(bigBlind, stack[bigPos]);

            stack[smallPos] -= sb;
            betInRound[smallPos] = sb;
            stack[bigPos] -= bb;
            betInRound[bigPos] = bb;
            pot += sb + bb;
            currentBet = Math.Max(sb, bb);

            string sbWho = smallPos == 0 ? "你" : "AI";
            string bbWho = bigPos == 0 ? "你" : "AI";
            AppendLog($"--- 新的一局 ---");
            AppendLog($"{sbWho} 下小盲 {sb}，{bbWho} 下大盲 {bb}");

            UpdateMoneyDisplay();

            // PreFlop：小盲先行動
            actionPlayer = smallPos;
            StartPlayerTurn();
        }

        private void StartPlayerTurn()
        {
            if (actionPlayer == 0)
            {
                // 玩家行動
                SetActionButtons(true);
                string toCallStr = (currentBet - betInRound[0]) > 0
                    ? $"（需跟注 {currentBet - betInRound[0]}）"
                    : "（可過牌）";
                AppendLog($"輪到你行動 {toCallStr}");
            }
            else
            {
                // AI 行動
                SetActionButtons(false);
                AIAction();
            }
        }

        private async void AIAction()
        {
            await Task.Delay(800); // 模擬思考

            int aiScore = GetBestOddsForPlayer(1);
            // 從綜合分數中解出基礎牌型等級 (score / 15^5)
            int aiLevel = aiScore / 759375;

            long toCall = currentBet - betInRound[1];
            Random rand = new Random();

            if (aiLevel >= 6) // 葫蘆以上
            {
                if (rand.Next(2) == 0)
                    ExecuteRaise(1, bigBlind * 3);
                else
                    ExecuteAllIn(1);
            }
            else if (aiLevel >= 1) // 一對以上
            {
                if (toCall == 0)
                {
                    if (rand.Next(3) == 0)
                        ExecuteRaise(1, bigBlind);
                    else
                        ExecuteCheck(1);
                }
                else
                {
                    if (rand.Next(4) == 0)
                        ExecuteRaise(1, bigBlind * 2);
                    else
                        ExecuteCall(1);
                }
            }
            else // 雜牌
            {
                if (toCall == 0)
                    ExecuteCheck(1);
                else if (rand.Next(3) == 0)
                    ExecuteCall(1);
                else
                    ExecuteFold(1);
            }
        }

        // ── 行動執行 ──────────────────────────────────────────────

        private void ExecuteCall(int p)
        {
            long toCall = Math.Min(currentBet - betInRound[p], stack[p]);
            stack[p] -= toCall;
            betInRound[p] += toCall;
            pot += toCall;
            string who = p == 0 ? "你" : "AI";
            AppendLog($"{who} 跟注 {toCall}");
            UpdateMoneyDisplay();
            AfterAction(p);
        }

        private void ExecuteCheck(int p)
        {
            string who = p == 0 ? "你" : "AI";
            AppendLog($"{who} 過牌");
            AfterAction(p);
        }

        private void ExecuteRaise(int p, long amount)
        {
            long toCall = currentBet - betInRound[p];
            long total = Math.Min(toCall + amount, stack[p]);
            if (total <= 0) { ExecuteCall(p); return; }

            stack[p] -= total;
            betInRound[p] += total;
            pot += total;
            currentBet = betInRound[p];
            string who = p == 0 ? "你" : "AI";
            AppendLog($"{who} 加注，本輪共下注 {betInRound[p]}");
            UpdateMoneyDisplay();
            AfterAction(p);
        }

        private void ExecuteFold(int p)
        {
            folded[p] = true;
            string who = p == 0 ? "你" : "AI";
            AppendLog($"{who} 棄牌");
            UpdateMoneyDisplay();
            EndHand();
        }

        private void ExecuteAllIn(int p)
        {
            long amount = stack[p];
            stack[p] = 0;
            betInRound[p] += amount;
            pot += amount;
            if (betInRound[p] > currentBet) currentBet = betInRound[p];
            allIn[p] = true;
            string who = p == 0 ? "你" : "AI";
            AppendLog($"{who} 全押 {amount}！");
            UpdateMoneyDisplay();
            AfterAction(p);
        }

        private void AfterAction(int p)
        {
            bool betBalanced = (betInRound[0] == betInRound[1])
                               || allIn[0] || allIn[1]
                               || folded[0] || folded[1];

            int next = 1 - p;

            if (betBalanced)
            {
                NextStage();
            }
            else
            {
                actionPlayer = next;
                StartPlayerTurn();
            }
        }

        private void NextStage()
        {
            betInRound[0] = 0;
            betInRound[1] = 0;
            currentBet = 0;

            if (folded[0] || folded[1])
            {
                EndHand();
                return;
            }

            gameStage++;

            // 在發牌（翻牌、轉牌、河牌）階段加入清脆的發牌提示音
            if (gameStage == 2)
            {
                PlayClickSound();
                AppendLog("--- Flop ---");
                ShowCommunityCards(3);
            }
            else if (gameStage == 3)
            {
                PlayClickSound();
                AppendLog("--- Turn ---");
                ShowCommunityCards(4);
            }
            else if (gameStage == 4)
            {
                PlayClickSound();
                AppendLog("--- River ---");
                ShowCommunityCards(5);
            }
            else if (gameStage >= 5)
            {
                ShowCommunityCards(5);
                Showdown();
                return;
            }

            UpdateMoneyDisplay();

            // Flop 以後，大盲後手先行動（非莊家位先行動）
            actionPlayer = 1 - dealerPos;
            StartPlayerTurn();
        }

        private void EndHand()
        {
            SetActionButtons(false);
            ShowCommunityCards(gameStage >= 4 ? 5 : gameStage >= 3 ? 4 : gameStage >= 2 ? 3 : 0);

            if (folded[0])
            {
                stack[1] += pot;
                AppendLog($"你棄牌，AI 贏得底池 {pot}");
                lblResult.Text = $"你棄牌！AI 贏得 {pot}";
            }
            else if (folded[1])
            {
                PlayShowdownSound(); // 玩家獲勝，播放慶祝音效
                stack[0] += pot;
                AppendLog($"AI 棄牌，你贏得底池 {pot}");
                lblResult.Text = $"AI 棄牌！你贏得 {pot}";
            }

            UpdateMoneyDisplay();
            dealerPos = 1 - dealerPos; // 莊家換邊
            btnNewGame.Enabled = true;
        }

        private void Showdown()
        {
            SetActionButtons(false);
            PlayShowdownSound(); // 進入攤牌結算，播放高級音效

            // 翻開 AI 底牌
            pic[1][0].Image = GetImage(playerPoker[1][0] + 1);
            pic[1][1].Image = GetImage(playerPoker[1][1] + 1);

            int score0 = GetBestOddsForPlayer(0);
            int score1 = GetBestOddsForPlayer(1);
            string hand0 = GetHandName(GetBestHandForPlayer(0));
            string hand1 = GetHandName(GetBestHandForPlayer(1));

            AppendLog($"--- 攤牌 ---");
            AppendLog($"你：{hand0}");
            AppendLog($"AI：{hand1}");

            if (score0 > score1)
            {
                stack[0] += pot;
                lblResult.Text = $"你贏了！{hand0} 勝 {hand1}，贏得 {pot}";
                AppendLog($"你贏得底池 {pot}");
            }
            else if (score1 > score0)
            {
                stack[1] += pot;
                lblResult.Text = $"AI 贏了！{hand1} 勝 {hand0}，你輸了 {pot}";
                AppendLog($"AI 贏得底池 {pot}");
            }
            else
            {
                long half = pot / 2;
                stack[0] += half;
                stack[1] += pot - half;
                lblResult.Text = $"平手！{hand0} 均分底池";
                AppendLog($"平手，各得 {half}");
            }

            UpdateMoneyDisplay();
            dealerPos = 1 - dealerPos;
            btnNewGame.Enabled = true;
        }

        #endregion

        #region 牌型評估

        private int GetBestOddsForPlayer(int playerIndex)
        {
            int[] all7 = new int[7];
            all7[0] = playerPoker[playerIndex][0];
            all7[1] = playerPoker[playerIndex][1];
            for (int i = 0; i < 5; i++) all7[i + 2] = communityPoker[i];

            int bestOdds = -1;
            for (int a = 0; a < 3; a++)
                for (int b = a + 1; b < 4; b++)
                    for (int c = b + 1; c < 5; c++)
                        for (int d = c + 1; d < 6; d++)
                            for (int e = d + 1; e < 7; e++)
                            {
                                int odds = GetOdds(new[] { all7[a], all7[b], all7[c], all7[d], all7[e] });
                                if (odds > bestOdds) bestOdds = odds;
                            }
            return bestOdds;
        }

        private int[] GetBestHandForPlayer(int playerIndex)
        {
            int[] all7 = new int[7];
            all7[0] = playerPoker[playerIndex][0];
            all7[1] = playerPoker[playerIndex][1];
            for (int i = 0; i < 5; i++) all7[i + 2] = communityPoker[i];

            int bestOdds = -1;
            int[] bestHand = null;
            for (int a = 0; a < 3; a++)
                for (int b = a + 1; b < 4; b++)
                    for (int c = b + 1; c < 5; c++)
                        for (int d = c + 1; d < 6; d++)
                            for (int e = d + 1; e < 7; e++)
                            {
                                int[] combo = { all7[a], all7[b], all7[c], all7[d], all7[e] };
                                int odds = GetOdds(combo);
                                if (odds > bestOdds) { bestOdds = odds; bestHand = combo; }
                            }
            return bestHand;
        }

        private int GetOdds(int[] hand5)
        {
            int[] color = new int[5], point = new int[5];
            for (int i = 0; i < 5; i++)
            {
                color[i] = hand5[i] % 4;
                int p = hand5[i] / 4;
                point[i] = (p == 0) ? 13 : p;
            }

            int[] cc = new int[4], pc = new int[15];
            for (int i = 0; i < 5; i++) { cc[color[i]]++; pc[point[i]]++; }

            var sortedPoints = point.OrderByDescending(p => pc[p]).ThenByDescending(p => p).ToArray();

            bool flush = cc.Max() == 5;

            var uniquePoints = point.Distinct().OrderBy(p => p).ToArray();
            bool isStraight = false;
            int straightHigh = 0;

            if (uniquePoints.Length == 5)
            {
                if (uniquePoints[4] - uniquePoints[0] == 4)
                {
                    isStraight = true;
                    straightHigh = uniquePoints[4];
                }
                else if (point.Contains(13) && point.Contains(1) && point.Contains(2) && point.Contains(3) && point.Contains(4))
                {
                    isStraight = true;
                    straightHigh = 4;
                    sortedPoints = new int[] { 4, 3, 2, 1, 13 };
                }
            }

            bool royal = isStraight && straightHigh == 13;

            int handLevel = 0;
            if (flush && royal) handLevel = 9;         // 皇家同花順
            else if (flush && isStraight) handLevel = 8;// 同花順
            else if (pc.Max() == 4) handLevel = 7;      // 四條
            else if (pc.Contains(3) && pc.Contains(2)) handLevel = 6; // 葫蘆
            else if (flush) handLevel = 5;              // 同花
            else if (isStraight) handLevel = 4;         // 順子
            else if (pc.Max() == 3) handLevel = 3;      // 三條
            else if (pc.Count(x => x == 2) == 2) handLevel = 2; // 兩對
            else if (pc.Max() == 2) handLevel = 1;      // 一對
            else handLevel = 0;                         // 雜牌

            int score = handLevel;
            for (int i = 0; i < 5; i++)
            {
                score = (score * 15) + sortedPoints[i];
            }

            return score;
        }

        private string GetHandName(int[] hand5)
        {
            int score = GetOdds(hand5);
            int handLevel = score / 759375;

            switch (handLevel)
            {
                case 9: return "皇家同花順";
                case 8: return "同花順";
                case 7: return "四條";
                case 6: return "葫蘆";
                case 5: return "同花";
                case 4: return "順子";
                case 3: return "三條";
                case 2: return "兩對";
                case 1: return "一對";
                default: return "雜牌";
            }
        }

        #endregion

        #region 日誌

        private void AppendLog(string msg)
        {
            lstLog.Items.Add(msg);
            lstLog.SelectedIndex = lstLog.Items.Count - 1;
        }

        #endregion

        #region 事件處理

        private void btnNewGame_Click(object sender, EventArgs e)
        {
            btnNewGame.Enabled = false;

            if (long.TryParse(txtSmallBlind.Text, out long sb) && sb > 0)
                smallBlind = sb;
            bigBlind = smallBlind * 2;

            StartNewGame();
        }

        private void btnCall_Click(object sender, EventArgs e)
        {
            SetActionButtons(false);
            ExecuteCall(0);
        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            SetActionButtons(false);
            ExecuteCheck(0);
        }

        private void btnRaise_Click(object sender, EventArgs e)
        {
            if (!long.TryParse(txtRaiseAmount.Text, out long amount) || amount <= 0)
            {
                MessageBox.Show("請輸入正確的加注金額！");
                return;
            }
            SetActionButtons(false);
            ExecuteRaise(0, amount);
        }

        private void btnFold_Click(object sender, EventArgs e)
        {
            SetActionButtons(false);
            ExecuteFold(0);
        }

        private void btnAllIn_Click(object sender, EventArgs e)
        {
            SetActionButtons(false);
            ExecuteAllIn(0);
        }

        private void frmPoker_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (gameStage < 1) return;
            switch (e.KeyChar)
            {
                case 'q':
                    playerPoker[0][0] = 51; playerPoker[0][1] = 47;
                    communityPoker[0] = 43; communityPoker[1] = 39; communityPoker[2] = 3;
                    communityPoker[3] = 0; communityPoker[4] = 1;
                    break;
                case 'w':
                    playerPoker[0][0] = 37; playerPoker[0][1] = 33;
                    communityPoker[0] = 29; communityPoker[1] = 25; communityPoker[2] = 21;
                    communityPoker[3] = 0; communityPoker[4] = 1;
                    break;
            }
            pic[0][0].Image = GetImage(playerPoker[0][0] + 1);
            pic[0][1].Image = GetImage(playerPoker[0][1] + 1);
            int comCount = gameStage >= 4 ? 5 : gameStage >= 3 ? 4 : gameStage >= 2 ? 3 : 0;
            ShowCommunityCards(comCount);
        }

        #endregion
    }
}