using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static _02LaboratoryExercise1.QueuingForm;

namespace _02LaboratoryExercise1
{
    public partial class AutomaticUpdate : Form
    {
        public AutomaticUpdate()
        {
            InitializeComponent();
            lblCurrentNumber.Text = QueueManager.CurrentNumber.ToString();
            QueueManager.OnNumberUpdated += UpdateLabel;
        }
        private void UpdateLabel(int newNumber)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => lblCurrentNumber.Text = newNumber.ToString()));
            }
            else
            {
                lblCurrentNumber.Text = newNumber.ToString();
            }
        }

        public static class QueueManager
        {
            private static int currentNumber = 0;

            public static event Action<int> OnNumberUpdated;

            public static int CurrentNumber => currentNumber;

            public static void NextNumber()
            {
                currentNumber++;
                OnNumberUpdated?.Invoke(currentNumber);
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

            QueuingForm queueDisplayForm = new QueuingForm();
            queueDisplayForm.Show();
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            QueueManager.OnNumberUpdated -= UpdateLabel;
        }

        private void timer1_Tick(object sender, EventArgs e)
        { 
            lblCurrentNumber.Text = CashierClass.CashierQueue.Peek().ToString();
            

        }
    }
}
