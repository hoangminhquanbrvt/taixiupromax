using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace taixiupromax
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        double dem = 0, solan = 0, tienbd = 1000; double tile = 0;
        private void label1_Click(object sender, EventArgs e)
        {
            int tiencuoc =Int32.Parse( textBox1.Text);
            solan++;
            Random random = new Random();
            int xs1 = random.Next(1, 7);
            int xs2 = random.Next(1, 7);
            int xs3 = random.Next(1, 7);            
            int tong = xs1 + xs2 + xs3;
            if (tienbd < tiencuoc)  { MessageBox.Show("Số dư không đủ", "LƯU Ý ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
            if (tiencuoc == 0) { MessageBox.Show("Tiền cược không được bằng không","LƯU Ý ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); return; }
            label4.Text = "Điểm của bạn lần lượt là: " + xs1 + ", " + xs2 + ", " + xs3;
            if (tong < 11)
            {
                label5.Text = "Xin chúc mừng bạn đã chọn đúng, kết quả là " + tong + "==>xỉu";
                dem++; tienbd += tiencuoc ;
            }
            else 
            { label5.Text = "Xin chia buồn bạn đã chọn sai, kết quả là " + tong + "==> tài";
                tienbd -= tiencuoc;
            }
            label6.Text = "số lần chọn đúng là: " + dem;
            label7.Text = "số lần đã chọn là: " + solan;
            label8.Text = "số tiền còn lại: " + tienbd;
            tile = (dem / solan) * 100;
            tile=Math.Round(tile,1);
            label9.Text = "Tỉ lệ thắng: " + tile + "%";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            tienbd = 1000; dem = 0; solan = 0; tile = 0;
            label8.Text = "số tiền còn lại: " + tienbd;
            label6.Text = "số lần chọn đúng là: " + dem;
            label7.Text = "số lần đã chọn là: " + solan;
            label4.Text = "";
            label5.Text = "";
            label9.Text = "Tỉ lệ thắng: " + tile + "%";
        }

        private void label2_Click(object sender, EventArgs e)
        {
            int tiencuoc = Convert.ToInt32(textBox1.Text);
            solan++;
            Random random = new Random();
            int xs1 = random.Next(1, 7);
            int xs2 = random.Next(1, 7);
            int xs3 = random.Next(1, 7);
            int tong = xs1 + xs2 + xs3;
            if (tienbd < tiencuoc)  
            { MessageBox.Show("Số dư không đủ","LƯU Ý ",MessageBoxButtons.OK,MessageBoxIcon.Exclamation); return; }
            if (tiencuoc == 0) 
            { MessageBox.Show("Tiền cược không được bằng không","LƯU Ý ", MessageBoxButtons.OK, MessageBoxIcon.Exclamation); 
                return; }
            label4.Text = "Điểm của bạn lần lượt là: " + xs1 + ", " + xs2 + ", " + xs3;
            if (tong < 11) 
            { 
                label5.Text = "Xin chia buồn bạn đã chọn sai, kết quả là " + tong + "==>xỉu";
                tienbd -= tiencuoc;
            }
            else
            {
                label5.Text = "Xin chúc mừng bạn đã chọn đúng, kết quả là " + tong + "==> tài";
                dem++; tienbd += tiencuoc ;
            }
            label6.Text = "số lần chọn đúng là: " + dem;
            label7.Text = "số lần đã chọn là: " + solan;
            label8.Text = "số tiền còn lại: " + tienbd;
             tile = (dem / solan) * 100;
            tile = Math.Round(tile, 1);
            label9.Text = "Tỉ lệ thắng: " + tile + "%";
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            label8.Text = "số tiền còn lại: " + tienbd;
        }
    }
}
