using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _02LaboratoryExercise1.AutomaticUpdate;
using static _02LaboratoryExercise1.QueuingForm;

namespace _02LaboratoryExercise1
{
    public partial class CashierWindowQueueForm : Form
    {
        public CashierWindowQueueForm()
        {
            InitializeComponent();
            DisplayCashierQueue(QueuingForm.CashierClass.CashierQueue);
    
            AutoRefresh();  
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            DisplayCashierQueue(QueuingForm.CashierClass.CashierQueue);

        }
        public void DisplayCashierQueue(IEnumerable CashierList)
        {
            listCashierQueue.Items.Clear();
            foreach (Object obj in CashierList)
            {
                listCashierQueue.Items.Add(obj.ToString());
            }
        }
        private void AutoRefresh()
        {
            Timer timer = new Timer();
            timer.Interval = (1 * 1000); // 1 sec.
            timer.Tick += new EventHandler(timer1_Tick); //timer1_tick represents the name of Tick Event
            timer.Start();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            DisplayCashierQueue(QueuingForm.CashierClass.CashierQueue);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            CashierClass.CashierQueue.Dequeue();
            QueueManager.NextNumber();
        }

        private void listCashierQueue_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
