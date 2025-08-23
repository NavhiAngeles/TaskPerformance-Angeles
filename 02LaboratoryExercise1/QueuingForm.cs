using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _02LaboratoryExercise1
{
    public partial class QueuingForm : Form
    {
        CashierClass cashier;
        CashierWindowQueueForm cashierWindowQueueForm;
        AutomaticUpdate AutomaticUpdate;
        public QueuingForm()
        {
  
            InitializeComponent();
            cashier = new CashierClass();
            cashierWindowQueueForm = new CashierWindowQueueForm();
            cashierWindowQueueForm.Show();
            AutomaticUpdate = new AutomaticUpdate();
            AutomaticUpdate.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            lblQueue.Text = cashier.CashierGeneratedNumber("P - ");
            CashierClass.getNumberInQueue = lblQueue.Text;
            CashierClass.CashierQueue.Enqueue(CashierClass.getNumberInQueue);
            AutomaticUpdate.timer1.Start();
        }
        public class CashierClass
        {
            private int x;
            public static string getNumberInQueue = "";
            public static Queue<string> CashierQueue;
            public CashierClass()
            {
                x = 10000;
                CashierQueue = new Queue<string>();
            }
            public string CashierGeneratedNumber(string CashierNumber)
            {
                x++;
                CashierNumber = CashierNumber + x.ToString();
                return CashierNumber; 
            }

        }
    }
}
