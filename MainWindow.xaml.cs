using Microsoft.Data.SqlClient;
using System.Numerics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using P2_kadaikaiketu1.Models;
using Microsoft.EntityFrameworkCore;

namespace P2_kadaikaiketu1
{
    public partial class MainWindow : Window
    {

        List<RirekiItem> memoItems = new List<RirekiItem>();//履歴ためるニューデータ stringではなくRirekiItemにしておくことで日付・カテゴリなど１セットで表示

        bool isSyunyu = true;
        int total = 0;
        public MainWindow()
        {
            InitializeComponent();
        }
        int mode = 0;

        private void syunyubtn_Click(object sender, RoutedEventArgs e)
        {
            KakeiboTable kakeiboTable = new KakeiboTable();
            mode = 0; // 収入モード
            syunyubtn.Background = Brushes.Orange;      // 収入をオレンジに
            sishutubtn.Background = Brushes.LightGray;
            isSyunyu = true;
            category.Items.Clear();
            category.Items.Add("給与");
            category.Items.Add("ボーナス");
            category.Items.Add("臨時");
            category.Items.Add("ハローワーク");
            kakeiboTable.Category = Console.ReadLine();
        }
        private void sishutubtn_Click(object sender, RoutedEventArgs e)
        {
            mode = 1; // 支出モード
            syunyubtn.Background = Brushes.LightGray;   // 収入をグレーに
            sishutubtn.Background = Brushes.SkyBlue;     // 支出を青に
            isSyunyu = false;
            category.Items.Clear();
            category.Items.Add("日用品");
            category.Items.Add("交通費");
            category.Items.Add("美容代");
            category.Items.Add("ご飯代");
            category.Items.Add("交際費");
            category.Items.Add("固定費");
        }
        private void upbtn_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(kingakutxt.Text, out int kingaku) == false)
            {
                MessageBox.Show("数字で再入力してください");
                return;
            }
            /////////////ここからでーたベース追加////////////////////////////////////////////////////
            var db = new P2_kadaikaiketu1.Models.CUsersUserSourceReposP2Kadaikaiketu1P2Kadaikaiketu1Database1MdfContext();
            // データの作成
            KakeiboTable data = new KakeiboTable();
            // テーブルの列名
            if (isSyunyu)
            {
                data.Amount = kingaku;
            }
            else
            {
                data.Amount = -kingaku;
            }

            data.Category = category.Text;
            data.Memo = memotxt.Text;

            // 選んだ日付を文字にして入れる
            if (date.SelectedDate != null)
            {
                data.Date = date.SelectedDate.Value.ToString("yyyy/MM/dd");
            }
            else
            {
                data.Date = DateTime.Now.ToString("yyyy/MM/dd");
            }
            // 保存処理
            db.KakeiboTables.Add(data);
            db.SaveChanges();
            db.Dispose();
            if (isSyunyu)
            {
                total += kingaku;
            }
            else
            {
                total -= kingaku;
            }
            totaltxt.Text = total.ToString("N0");
            RirekiItem newItem = new RirekiItem
            {
                Date = data.Date,　//入力された日付をRirekiItemに入れる
                Kubun = isSyunyu ? "【収入】" : "【支出】",　//区分のチェック収入であれば収入、そうでなければ支出を
                Category = data.Category,//選んだカテゴリを入れる
                Amount = kingaku  //入力した金額を入れる
            };
            // リストの先頭に挿入
            memoItems.Insert(0, newItem);
            //  ListView が勝手にきれいに並べてくれる
            rirekiView.ItemsSource = null;
            rirekiView.ItemsSource = memoItems;

            kingakutxt.Text = "";
            memotxt.Text = "";
            category.SelectedIndex = -1;
            date.SelectedDate = null;

        }
        private void ComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }
        private void rireki_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
        }
        public class RirekiItem
        {
            public string Date { get; set; }
            public string Kubun { get; set; }
            public string Category { get; set; }
            public int Amount { get; set; }
            public string AmountString => Amount.ToString("N0") + "円";
        }
    }

}
