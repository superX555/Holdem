namespace Holdem
{
    partial class frmPoker
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpPoker = new System.Windows.Forms.GroupBox();
            this.grpCommunity = new System.Windows.Forms.GroupBox();
            this.grpAction = new System.Windows.Forms.GroupBox();
            this.grpInfo = new System.Windows.Forms.GroupBox();
            this.grpLog = new System.Windows.Forms.GroupBox();

            // 行動按鈕與輸入項
            this.btnCall = new System.Windows.Forms.Button();
            this.btnRaise = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.btnFold = new System.Windows.Forms.Button();
            this.btnAllIn = new System.Windows.Forms.Button();
            this.btnNewGame = new System.Windows.Forms.Button();
            this.txtRaiseAmount = new System.Windows.Forms.TextBox();
            this.lblRaiseHint = new System.Windows.Forms.Label();

            // 資訊標籤
            this.lblPlayerStack = new System.Windows.Forms.Label();
            this.lblAIStack = new System.Windows.Forms.Label();
            this.lblPot = new System.Windows.Forms.Label();
            this.lblBlind = new System.Windows.Forms.Label();
            this.lblPlayerBet = new System.Windows.Forms.Label();
            this.lblAIBet = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();

            // 盲注設定
            this.lblSmallBlind = new System.Windows.Forms.Label();
            this.txtSmallBlind = new System.Windows.Forms.TextBox();

            // 日誌
            this.lstLog = new System.Windows.Forms.ListBox();

            this.grpAction.SuspendLayout();
            this.grpInfo.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            // ── 配色與字型主體（精緻化核心） ──
            System.Drawing.Font mainFont = new System.Drawing.Font("Microsoft JhengHei", 11F, System.Drawing.FontStyle.Bold);
            System.Drawing.Color darkBg = System.Drawing.Color.FromArgb(32, 32, 32);       // 視窗深灰底色
            System.Drawing.Color panelBg = System.Drawing.Color.FromArgb(45, 45, 48);     // 群組框灰黑底色
            System.Drawing.Color tableGreen = System.Drawing.Color.FromArgb(20, 80, 40);   // 撲克牌桌綠色
            System.Drawing.Color textLight = System.Drawing.Color.FromArgb(240, 240, 240); // 亮色文字
            System.Drawing.Color textGold = System.Drawing.Color.FromArgb(255, 215, 0);    // 金色強調字

            // ── grpPoker（玩家手牌區 - 牌桌綠）──
            this.grpPoker.BackColor = tableGreen;
            this.grpPoker.Font = mainFont;
            this.grpPoker.ForeColor = textLight;
            this.grpPoker.Location = new System.Drawing.Point(12, 12);
            this.grpPoker.Size = new System.Drawing.Size(700, 160);
            this.grpPoker.Text = " ♦ ♣ 手牌（左：你  右：AI） ♥ ♠";
            this.grpPoker.TabStop = false;

            // ── grpCommunity（公共牌區 - 牌桌綠）──
            this.grpCommunity.BackColor = tableGreen;
            this.grpCommunity.Font = mainFont;
            this.grpCommunity.ForeColor = textLight;
            this.grpCommunity.Location = new System.Drawing.Point(12, 178);
            this.grpCommunity.Size = new System.Drawing.Size(700, 160);
            this.grpCommunity.Text = " 🃏 公共牌 BOARD";
            this.grpCommunity.TabStop = false;

            // ── grpInfo（資訊區）──
            this.grpInfo.Controls.Add(this.lblPlayerStack);
            this.grpInfo.Controls.Add(this.lblAIStack);
            this.grpInfo.Controls.Add(this.lblPot);
            this.grpInfo.Controls.Add(this.lblBlind);
            this.grpInfo.Controls.Add(this.lblPlayerBet);
            this.grpInfo.Controls.Add(this.lblAIBet);
            this.grpInfo.Controls.Add(this.lblResult);
            this.grpInfo.Controls.Add(this.lblSmallBlind);
            this.grpInfo.Controls.Add(this.txtSmallBlind);
            this.grpInfo.Controls.Add(this.btnNewGame);
            this.grpInfo.BackColor = panelBg;
            this.grpInfo.Font = mainFont;
            this.grpInfo.ForeColor = textGold; // 標題用金色
            this.grpInfo.Location = new System.Drawing.Point(720, 12);
            this.grpInfo.Size = new System.Drawing.Size(350, 326);
            this.grpInfo.Text = "📊 數據資訊";
            this.grpInfo.TabStop = false;

            // 資訊標籤排版與配色
            int lx = 20, ly = 32, lh = 28;
            SetLabel(lblPlayerStack, lx, ly, 310, "你的籌碼：10000", textLight); ly += lh;
            SetLabel(lblAIStack, lx, ly, 310, "AI 籌碼：10000", textLight); ly += lh;
            SetLabel(lblPot, lx, ly, 310, "總底池 POT：0", textGold); ly += lh + 4; // 底池用金色
            SetLabel(lblPlayerBet, lx, ly, 310, "你本輪下注：0", System.Drawing.Color.LightSkyBlue); ly += lh;
            SetLabel(lblAIBet, lx, ly, 310, "AI 本輪下注：0", System.Drawing.Color.LightPink); ly += lh;
            SetLabel(lblBlind, lx, ly, 310, "小盲：100  大盲：200", System.Drawing.Color.LightGray); ly += lh + 10;

            // 小盲輸入框
            this.lblSmallBlind.AutoSize = true;
            this.lblSmallBlind.ForeColor = textLight;
            this.lblSmallBlind.Location = new System.Drawing.Point(lx, ly + 3);
            this.lblSmallBlind.Text = "設定小盲：";

            this.txtSmallBlind.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtSmallBlind.ForeColor = textLight;
            this.txtSmallBlind.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSmallBlind.Location = new System.Drawing.Point(lx + 85, ly);
            this.txtSmallBlind.Size = new System.Drawing.Size(80, 27);
            this.txtSmallBlind.Text = "100";
            this.txtSmallBlind.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            ly += lh + 15;

            // 開始新局按鈕 (醒目的深藍/靛藍色)
            SetFlatButton(btnNewGame, lx, ly, 140, 38, "開始新局 🔄", System.Drawing.Color.FromArgb(30, 80, 150), textLight);
            this.btnNewGame.Click += new System.EventHandler(this.btnNewGame_Click);
            ly += 46;

            // 結果提示標籤
            this.lblResult.Location = new System.Drawing.Point(lx, ly);
            this.lblResult.Size = new System.Drawing.Size(310, 28);
            this.lblResult.ForeColor = System.Drawing.Color.Crimson;
            this.lblResult.Font = new System.Drawing.Font("Microsoft JhengHei", 12F, System.Drawing.FontStyle.Bold);

            // ── grpAction（下注動作區）──
            this.grpAction.Controls.Add(this.btnCheck);
            this.grpAction.Controls.Add(this.btnCall);
            this.grpAction.Controls.Add(this.btnFold);
            this.grpAction.Controls.Add(this.btnAllIn);
            this.grpAction.Controls.Add(this.lblRaiseHint);
            this.grpAction.Controls.Add(this.txtRaiseAmount);
            this.grpAction.Controls.Add(this.btnRaise);
            this.grpAction.BackColor = panelBg;
            this.grpAction.Font = mainFont;
            this.grpAction.ForeColor = textLight;
            this.grpAction.Location = new System.Drawing.Point(12, 344);
            this.grpAction.Size = new System.Drawing.Size(700, 160);
            this.grpAction.Text = "🎮 玩家行動";
            this.grpAction.TabStop = false;

            // 動作按鈕配色方案 (扁平化、特色主題色)
            int ax = 20, ay = 35, aw = 110, ah = 42, gap = 15;
            // 過牌/跟注用暗綠與藍色，棄牌用警告紅，全押用危險橘黃
            SetFlatButton(btnCheck, ax, ay, aw, ah, "過牌 (Check)", System.Drawing.Color.FromArgb(40, 100, 80), textLight); btnCheck.Click += new System.EventHandler(btnCheck_Click); ax += aw + gap;
            SetFlatButton(btnCall, ax, ay, aw, ah, "跟注 (Call)", System.Drawing.Color.FromArgb(40, 80, 130), textLight); btnCall.Click += new System.EventHandler(btnCall_Click); ax += aw + gap;
            SetFlatButton(btnFold, ax, ay, aw, ah, "棄牌 (Fold)", System.Drawing.Color.FromArgb(150, 40, 40), textLight); btnFold.Click += new System.EventHandler(btnFold_Click); ax += aw + gap;
            SetFlatButton(btnAllIn, ax, ay, aw, ah, "全押 ALL-IN", System.Drawing.Color.FromArgb(180, 90, 20), textGold); btnAllIn.Click += new System.EventHandler(btnAllIn_Click);

            // 第二排：加注區域
            int ax2 = 20, ay2 = 98;
            this.lblRaiseHint.AutoSize = true;
            this.lblRaiseHint.ForeColor = textLight;
            this.lblRaiseHint.Location = new System.Drawing.Point(ax2, ay2 + 6);
            this.lblRaiseHint.Text = "加注金額：";

            this.txtRaiseAmount.BackColor = System.Drawing.Color.FromArgb(60, 60, 60);
            this.txtRaiseAmount.ForeColor = textGold;
            this.txtRaiseAmount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRaiseAmount.Location = new System.Drawing.Point(ax2 + 85, ay2 + 4);
            this.txtRaiseAmount.Size = new System.Drawing.Size(100, 27);
            this.txtRaiseAmount.Text = "200";
            this.txtRaiseAmount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            SetFlatButton(btnRaise, ax2 + 205, ay2, aw, ah, "加注 (Raise)", System.Drawing.Color.FromArgb(100, 50, 120), textLight);
            btnRaise.Click += new System.EventHandler(btnRaise_Click);

            // ── grpLog（對局記錄區）──
            this.grpLog.Controls.Add(this.lstLog);
            this.grpLog.BackColor = panelBg;
            this.grpLog.Font = new System.Drawing.Font("Microsoft JhengHei", 10F, System.Drawing.FontStyle.Bold);
            this.grpLog.ForeColor = textLight;
            this.grpLog.Location = new System.Drawing.Point(720, 344);
            this.grpLog.Size = new System.Drawing.Size(350, 160);
            this.grpLog.Text = "📜 對局記錄";
            this.grpLog.TabStop = false;

            // 讓列表框也變成暗色系
            this.lstLog.BackColor = System.Drawing.Color.FromArgb(24, 24, 24);
            this.lstLog.ForeColor = System.Drawing.Color.FromArgb(200, 240, 200); // 紀錄文字用淡綠色，很有終端機/電子遊戲感
            this.lstLog.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lstLog.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstLog.Location = new System.Drawing.Point(10, 25);
            this.lstLog.Size = new System.Drawing.Size(330, 125);
            this.grpLog.Padding = new System.Windows.Forms.Padding(10, 8, 10, 10);

            // ── Form 主視窗設定 ──
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = darkBg; // 整個表單的大底色
            this.ClientSize = new System.Drawing.Size(1085, 520);
            this.Controls.Add(this.grpPoker);
            this.Controls.Add(this.grpCommunity);
            this.Controls.Add(this.grpInfo);
            this.Controls.Add(this.grpAction);
            this.Controls.Add(this.grpLog);
            this.KeyPreview = true;
            this.Name = "frmPoker";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "德州撲克 Texas Hold'em (Premium Edition)";
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.frmPoker_KeyPress);

            this.grpAction.ResumeLayout(false);
            this.grpAction.PerformLayout();
            this.grpInfo.ResumeLayout(false);
            this.grpInfo.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        // 輔助方法：快速設定 Label (新增支援自訂顏色)
        private void SetLabel(System.Windows.Forms.Label lbl, int x, int y, int w, string text, System.Drawing.Color color)
        {
            lbl.Location = new System.Drawing.Point(x, y);
            lbl.Size = new System.Drawing.Size(w, 24);
            lbl.Text = text;
            lbl.ForeColor = color;
        }

        // 新增輔助方法：快速建立精緻的扁平化按鈕 (Flat Button)
        private void SetFlatButton(System.Windows.Forms.Button btn, int x, int y, int w, int h, string text, System.Drawing.Color backColor, System.Drawing.Color foreColor)
        {
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(w, h);
            btn.Text = text;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0; // 移除預設的醜邊框
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Cursor = System.Windows.Forms.Cursors.Hand; // 滑鼠移上去變手指
            btn.UseVisualStyleBackColor = false;
        }

        // 控制項宣告
        private System.Windows.Forms.GroupBox grpPoker;
        private System.Windows.Forms.GroupBox grpCommunity;
        private System.Windows.Forms.GroupBox grpAction;
        private System.Windows.Forms.GroupBox grpInfo;
        private System.Windows.Forms.GroupBox grpLog;

        private System.Windows.Forms.Button btnCall;
        private System.Windows.Forms.Button btnRaise;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Button btnFold;
        private System.Windows.Forms.Button btnAllIn;
        private System.Windows.Forms.Button btnNewGame;

        private System.Windows.Forms.TextBox txtRaiseAmount;
        private System.Windows.Forms.TextBox txtSmallBlind;
        private System.Windows.Forms.Label lblRaiseHint;
        private System.Windows.Forms.Label lblSmallBlind;
        private System.Windows.Forms.Label lblPlayerStack;
        private System.Windows.Forms.Label lblAIStack;
        private System.Windows.Forms.Label lblPot;
        private System.Windows.Forms.Label lblBlind;
        private System.Windows.Forms.Label lblPlayerBet;
        private System.Windows.Forms.Label lblAIBet;
        private System.Windows.Forms.Label lblResult;

        private System.Windows.Forms.ListBox lstLog;
    }
}

