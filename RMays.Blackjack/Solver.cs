using RMays.Blackjack.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMays.Blackjack
{
    public partial class Solver : Form
    {
        private DeckState state = new DeckState();

        public Solver()
        {
            InitializeComponent();
            state.Reset(1);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Log(state.ToString());
            Log($"Hash code: {state.GetHashCode()}");
            state.Frequencies[0]--;
        }

        private void Log(string message)
        {
            txtLog.Text += message + Environment.NewLine;
        }
    }
}
