namespace TopluTasimaSistemi
{
    public partial class Form1 : Form
    {
        ITasimaAraci arac;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Otobus")
            {
                Otobus entity = new Otobus();
                ITasimaAraci arac = entity;

                arac.Kapasite = Convert.ToInt32(textBox1.Text);
                arac.GuzergahNo = Convert.ToInt32(textBox2.Text);

                string sonuc = arac.YolcuAl();
                listBox1.Items.Add(sonuc);
            }
            else if (comboBox1.Text == "Metro")
            {
                Metro entity = new Metro();
                ITasimaAraci arac = entity;

                arac.Kapasite = Convert.ToInt32(textBox1.Text);
                arac.GuzergahNo = Convert.ToInt32(textBox2.Text);

                string sonuc = arac.YolcuAl();
                listBox1.Items.Add(sonuc);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.Text == "Otobus")
            {
                Otobus entity = new Otobus();
                ITasimaAraci arac = entity;

                arac.Kapasite = Convert.ToInt32(textBox1.Text);
                arac.GuzergahNo = Convert.ToInt32(textBox2.Text);

                string sonuc = arac.UcretTahsilEt();
                listBox1.Items.Add(sonuc);
            }
            else if (comboBox1.Text == "Metro")
            {
                Metro entity = new Metro();
                ITasimaAraci arac = entity;

                arac.Kapasite = Convert.ToInt32(textBox1.Text);
                arac.GuzergahNo = Convert.ToInt32(textBox2.Text);

                string sonuc = arac.UcretTahsilEt();
                listBox1.Items.Add(sonuc);
            }
        }
    }
    
}
