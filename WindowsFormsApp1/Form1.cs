using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        double forsta_tal = 0;
        string raknesatt = "";
        double Minnessparad = 0;


        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            label2.Visible = false;
            label1.Visible = true;
            label3.Visible = false;
            label4.Visible = false;
            forsta_tal = Convert.ToDouble(textBox1.Text);
            raknesatt = "+";
            textBox1.Text = "";
            
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)

        {
            label1.Visible = false;
            label2.Visible = true;
            label3.Visible = false;
            label4.Visible = false;
            forsta_tal = Convert.ToDouble(textBox1.Text);
            raknesatt = "-";
            textBox1.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = true;
            label4.Visible = false;
            forsta_tal = Convert.ToDouble(textBox1.Text);
            raknesatt = "/";
            textBox1.Text = "";

        }

        private void button4_Click(object sender, EventArgs e)
        {
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = true;
            
            forsta_tal = Convert.ToDouble(textBox1.Text);
            raknesatt = "*";
            textBox1.Text = "";



        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
           
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button12_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "1";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "2";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "3";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "4";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "6";
        }

        private void button14_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "7";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "8";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "9";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + "0";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            textBox1.Text = textBox1.Text + ",";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            if (raknesatt == "+") 
            {
                textBox1.Text = Convert.ToString(forsta_tal + Convert.ToDouble(textBox1.Text));
            }
            else if (raknesatt == "-")
            {
                textBox1.Text = Convert.ToString(forsta_tal - Convert.ToDouble(textBox1.Text));
            }
            else if (raknesatt == "*")
            {
                textBox1.Text = Convert.ToString(forsta_tal * Convert.ToDouble(textBox1.Text));
            }
            else if (raknesatt == "/")
            {
                textBox1.Text = Convert.ToString(forsta_tal / Convert.ToDouble(textBox1.Text));
            }
            
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
        }

        private void button17_Click(object sender, EventArgs e)
        {
            textBox1.Text = "";
            forsta_tal = 0;
            raknesatt = "";
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            label6.Visible = false;
            label7.Visible = false;
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button18_Click(object sender, EventArgs e)
        { //M+
            Minnessparad = 0;
            Minnessparad = Minnessparad + Convert.ToDouble(textBox1.Text);
            
        }

        private void button19_Click(object sender, EventArgs e)
        { // MR
            textBox1.Text = Convert.ToString(Minnessparad);
        }

        private void button20_Click(object sender, EventArgs e)
        { //mc
            Minnessparad = 0;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button21_Click(object sender, EventArgs e)
        { // pi
            textBox1.Text = textBox1.Text + "3,141";
        }

        private void button22_Click(object sender, EventArgs e)
        {
            //upphöjt till 2
            Double upphojt = Convert.ToDouble(textBox1.Text);
            Double V = upphojt * upphojt;
            textBox1.Text = Convert.ToString(V);
        }

        private void button23_Click(object sender, EventArgs e)
        {
            //roten ur
            double roten = Convert.ToDouble(textBox1.Text);
            double R = Math.Sqrt(roten);
            textBox1.Text = Convert.ToString(R);
        }

        private void button24_Click(object sender, EventArgs e)
        {
            //binary to decimal
            string binaryString = textBox1.Text;
            int decimalValue = Convert.ToInt32(binaryString, 2);
            textBox1.Text = Convert.ToString(decimalValue);




        }

        private void button26_Click(object sender, EventArgs e)
        { 
            // %
            if (raknesatt == "+")
                {
                textBox1.Text = Convert.ToString(forsta_tal + (forsta_tal * Convert.ToDouble(textBox1.Text) / 100));
            }
             else if (raknesatt == "-")
            {
                textBox1.Text = Convert.ToString(forsta_tal - (forsta_tal * Convert.ToDouble(textBox1.Text) / 100));
            }



            else if  (raknesatt == "*")
            {
                  textBox1.Text = Convert.ToString(forsta_tal * (Convert.ToDouble(textBox1.Text) / 100));
            }
                else if (raknesatt == "/")
                {
                    textBox1.Text = Convert.ToString(forsta_tal / (Convert.ToDouble(textBox1.Text) / 100));
                }



        }

        private void button25_Click(object sender, EventArgs e)
        {
            //decimal to binary
            int decimalNumber = Convert.ToInt32(textBox1.Text);
                


        }

        private void button27_Click(object sender, EventArgs e)
        {
            //cos
            label5.Visible = true;
            textBox1.Text = textBox1.Text + "elis suger";


        }

        private void button28_Click(object sender, EventArgs e)
        {

            //sin
            label6.Visible = true;
        }

        private void button29_Click(object sender, EventArgs e)
        {
            //tan
            label7.Visible = true;
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
    }
}







