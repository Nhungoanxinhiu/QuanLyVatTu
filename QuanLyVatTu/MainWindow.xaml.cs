using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using QuanLyVatTu.Data;

namespace QuanLyVatTu
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        Entities db = new Entities();
        

        public MainWindow()
        {
            InitializeComponent();
        }

        private void LoadData()
        {
            dgvVatTu.ItemsSource = db.vATTUs.ToList();
            
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void dgvVatTu_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dgvVatTu.SelectedItem is vATTU selectedItem)
            {
                txtxMavatTu.Text = selectedItem.MaVatTu;
                txtTenvattu.Text = selectedItem.TenVatTu;
                txtxMaNSX.Text = selectedItem.MaNSX;
                dtNgay.SelectedDate = selectedItem.NgaySanXuat;
                txtIDVT.Text = (dgvVatTu.SelectedIndex + 1).ToString();// dòng này để ID tự thêm 1
            }
        }

        private void btnThem_Click(object sender, RoutedEventArgs e)
        {
            var vt = new vATTU()
            {
                MaVatTu = txtxMavatTu.Text,
                TenVatTu = txtTenvattu.Text,
                MaNSX = txtxMaNSX.Text,
                NgaySanXuat = dtNgay.SelectedDate
            };

            db.vATTUs.Add(vt);
            db.SaveChanges();
            LoadData();
        }

        private void btnSua_Click(object sender, RoutedEventArgs e)
        {
            var vt = db.vATTUs.Find(txtxMavatTu.Text);

            if (vt == null) return;

            vt.TenVatTu = txtTenvattu.Text;
            vt.MaNSX = txtxMaNSX.Text;
            vt.NgaySanXuat = dtNgay.SelectedDate;

            db.SaveChanges();
            LoadData();
        }

        private void btnXoa_Click(object sender, RoutedEventArgs e)
        {
            var vt = db.vATTUs.Find(txtxMavatTu.Text);

            if (vt == null) return;

            db.vATTUs.Remove(vt);
            db.SaveChanges();
            LoadData();
        }

        private void btnTim_Click(object sender, RoutedEventArgs e)
        {
            string key = txtTim.Text.ToLower();

            dgvVatTu.ItemsSource = db.vATTUs
                .Where(x => x.MaVatTu.ToLower().Contains(key) ||
                            x.TenVatTu.ToLower().Contains(key))
                .ToList();
        }

        private void btnLoad_Click(object sender, RoutedEventArgs e)
        {
            txtTim.Clear();
            txtxMavatTu.Clear();
            txtTenvattu.Clear();
            txtxMaNSX.Clear();
            dtNgay.SelectedDate = null;
            LoadData();
        }

        private void btnThoat_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
       "Bạn có chắc muốn thoát chương trình không?",
       "Xác nhận",
       MessageBoxButton.YesNo,
       MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                this.Close();
            }
        }
    }
}
