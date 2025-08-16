using System.Diagnostics.Eventing.Reader;

namespace KanjiDirrerenceHunt
{
    public partial class FormGame : Form
    {
        //　正解の文字（1つだけ）
        string correctText = "荻";

        //　間違いの文字（24個並ぶ）
        string mistakeText = "萩";

        //　経過時間
        double nowTime;

        public FormGame()
        {
            InitializeComponent();
        }

        //　25個のボタンをいずれかクリックしたとき（共通で呼ばれる）
        private void button_Click(object sender, EventArgs e)
        {
            //　時間の計測　終了
            if (((Button)sender).Text == correctText)
            {
                timer1.Stop();
            }

            //　間違えた場合、ペナルティ＋10秒
            else
            {
                nowTime = nowTime + 10;
            }

        }

        //　スタートボタンをクリックしたとき
        private void buttonStart_Click(object sender, EventArgs e)
        {
            //　探す文字を表示
            textHunt.Text = correctText;

            //　乱数を生成するためのインスタンスを生成
            Random rnd = new Random();

            //　0～24の乱数を取得
            int randomResult = rnd.Next(25);


            //　splitContainerの下部のPanel2に乗っている
            //　ButtonのTextをすべて間違いの文字にする
            for (int i = 0; i < splitContainer1.Panel2.Controls.Count; i++)
            {
                splitContainer1.Panel2.Controls[i].Text = mistakeText;
            }

            //　ランダムで1つだけ正解の文字にする
            splitContainer1.Panel2.Controls[randomResult].Text = correctText;


            //　タイマースタート
            nowTime = 0;　//　タイマーの初期化
            timer1.Start();
        }

        //　0.02秒置きに呼ばれるタイマーのイベントハンドラー
        private void timer1_Tick(object sender, EventArgs e)
        {
            nowTime = nowTime + 0.02;
            textTimer.Text=nowTime.ToString("0.00");
        }
        

        
        private void strText25()
        {

        }
    }
}
