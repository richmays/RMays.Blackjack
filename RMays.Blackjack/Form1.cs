using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RMays.Blackjack
{
    public partial class Form1 : Form
    {
        private static int BLACKJACK_INDEX => 11;
        private Random rand = new Random((int)(DateTime.Now.Ticks % int.MaxValue));
        private long[] counts = new long[23];
        private long totalRuns = 0;
        private Dictionary<int, List<decimal>> TargetPercentages = new Dictionary<int, List<decimal>>();
        private List<string> BustCards = new List<string>();


        public Form1()
        {
            InitializeComponent();
            ClearCounts();
            backgroundWorker1.WorkerSupportsCancellation = true;

            TargetPercentages.Add(2, new List<decimal>
            {
                0.13980914m, 0.13490735m, 0.129655433m, 0.124026456m, 0.117993485m, 0.353608136m
            });
            TargetPercentages.Add(3, new List<decimal>
            {
                0.135033988m, 0.130482326m, 0.125580537m, 0.12032862m, 0.114699643m, 0.373874885m
            });
            TargetPercentages.Add(4, new List<decimal>
            {
                0.130489736m, 0.125938074m, 0.121386413m, 0.116484624m, 0.111232707m, 0.394468446m
            });
            TargetPercentages.Add(5, new List<decimal>
            {
                0.122251285m, 0.122251285m, 0.117699624m, 0.113147963m, 0.108246173m, 0.41640367m
            });
            TargetPercentages.Add(6, new List<decimal>
            {
                0.165438177m, 0.106266579m, 0.106266579m, 0.101714918m, 0.097163256m, 0.423150492m
            });
            TargetPercentages.Add(7, new List<decimal>
            {
                0.368566194m, 0.137796963m, 0.078625365m, 0.078625365m, 0.074073704m, 0.262312408m
            });
            TargetPercentages.Add(8, new List<decimal>
            {
                0.128566544m, 0.359335775m, 0.128566544m, 0.069394947m, 0.069394947m, 0.244741242m
            });
            TargetPercentages.Add(9, new List<decimal>
            {
                0.119995441m, 0.119995441m, 0.350764672m, 0.119995441m, 0.060823844m, 0.228425159m
            });
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!backgroundWorker1.IsBusy)
            {
                button1.Text = "Stop";
                backgroundWorker1.RunWorkerAsync(this.comboBox1.Text);
            }
            else if (backgroundWorker1.WorkerSupportsCancellation)
            {
                button1.Text = "Go";
                backgroundWorker1.CancelAsync();
            }
            else
            {
                int abc = 123;
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            var worker = sender as BackgroundWorker;
            //ClearLog();

            int currPoints;
            bool canceling = false;
            List<int> cardsForThisHand = new List<int>();
            while (!canceling)
            {
                for (int i = 0; i < 10000000; i++)
                {
                    if (worker.CancellationPending)
                    {
                        e.Cancel = true;
                        canceling = true;
                        break;
                    }
                    cardsForThisHand.Clear();
                    currPoints = GetStartingPoints((string)e.Argument);
                    cardsForThisHand.Add(currPoints);
                    var isSoft = false;
                    var currCards = 1;
                    //Log($"Dealer's up card: {e.Argument}");

                    while (currPoints < 17)
                    {
                        //Log($"  Current points: {currPoints}");
                        var card = rand.Next(13) + 1;
                        cardsForThisHand.Add(card);
                        //Log($"Next card: {card}");
                        currCards++;
                        if (card >= 10)
                        {
                            currPoints += 10;
                        }
                        else if (card >= 2 && card <= 9)
                        {
                            currPoints += card;
                        }
                        else if (card == 1)
                        {
                            if (isSoft)
                            {
                                currPoints += 1;
                            }
                            else
                            {
                                currPoints += 11;
                                isSoft = true;
                            }
                        }
                        //Log($"  Is soft: {(isSoft ? "Yes" : "No")}");

                        if (currPoints > 21 && isSoft)
                        {
                            currPoints -= 10;
                            isSoft = false;
                            //Log("  Soft, but we would have busted, so subtract 10, and we're no longer soft.");
                            //Log($"  Current points: {currPoints}");
                        }
                    }

                    if (currPoints > 22) currPoints = 22;

                    /*
                    if (currPoints == 21 && currCards == 2)
                    {
                        counts[BLACKJACK_INDEX]++;
                    }
                    else
                    {
                        counts[currPoints]++;
                    }
                    */
                    //Log($"Done.  Total points: {(currPoints <= 21 ? currPoints.ToString() : "Bust!")}");
                    counts[currPoints]++;

                    totalRuns++;

                    //if (chkTrace.Checked)
                    //{
                    //    // Jump out if the Trace checkbox is checked.
                    //    canceling = true;
                    //    break;
                    //}

                    /*
                    // Print the cards that caused us to bust.
                    if (currPoints == 22)
                    {
                        // Let's only look at hands with an ace.
                        if (cardsForThisHand.Contains(1))
                        {
                            var hand = string.Join(", ", cardsForThisHand);
                            if (!BustCards.Contains(hand))
                            {
                                BustCards.Add(hand);
                                ClearLog();
                                Log($"Bust hands: {BustCards.Count()}");
                            }

                            
                            //Log($"Cards used to bust: {string.Join(", ", cardsForThisHand)}");
                            //e.Cancel = true;
                            //canceling = true;
                            //break;
                            
                        }
                    }
                    */
                }

                PrintPercentages();

                if (!canceling)
                {
                    UpdateChart((string)e.Argument);
                }
            }
        }

        private void ClearCounts()
        {
            for (int i = 0; i < 23; i++)
            {
                counts[i] = 0;
            }

            totalRuns = 0;
        }

        private void Log(string text)
        {
            //if (!chkTrace.Checked) return;
            if (txtTrace.InvokeRequired)
            {
                Invoke((MethodInvoker)delegate
                {
                    txtTrace.Text += text + Environment.NewLine;
                });
            }
        }

        private void ClearLog()
        {
            //if (!chkTrace.Checked) return;
            if (txtTrace.InvokeRequired)
            {
                Invoke((MethodInvoker)delegate
                {
                    txtTrace.Text = "";
                });
            }
        }

        private int GetStartingPoints(string dropdownValue)
        {
            if (dropdownValue.Length == 1)
            {
                var ch = dropdownValue[0];
                if (ch >= '2' && ch <= '9')
                {
                    return ch - '0';
                }

                if (ch == 'A')
                {
                    return 11;
                }

                return 10;
            }
            else
            {
                return int.Parse(dropdownValue);
            } 
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            ClearCounts();
            PrintPercentages(); // "");
        }

        private void PrintPercentages() // string startingUpCard)
        {
            // Update the text fields.
            UpdateTextForTextbox(txt17, (counts[17] * 100.0 / totalRuns).ToString());
            UpdateTextForTextbox(txt18, (counts[18] * 100.0 / totalRuns).ToString());
            UpdateTextForTextbox(txt19, (counts[19] * 100.0 / totalRuns).ToString());
            UpdateTextForTextbox(txt20, (counts[20] * 100.0 / totalRuns).ToString());
            UpdateTextForTextbox(txt21, (counts[21] * 100.0 / totalRuns).ToString());
            UpdateTextForTextbox(txt22, (counts[22] * 100.0 / totalRuns).ToString());
            UpdateTextForTextbox(txtBJ, (counts[BLACKJACK_INDEX] * 100.0 / totalRuns).ToString());
            UpdateTextForLabel(lblTotalHands, totalRuns.ToString());
            /*
            if (!string.IsNullOrWhiteSpace(startingUpCard))
            {
                UpdateChart(startingUpCard);
            }
            */
        }

        private void UpdateChart(string startingUpCard)
        {
            ClearLog();
            StringBuilder sb = new StringBuilder();
            int startingUpCardValue;
            if (int.TryParse(startingUpCard, out startingUpCardValue) && startingUpCardValue >= 2 && startingUpCardValue <= 9)
            {
                decimal variance = 0m;
                sb.AppendLine($"Differences for {startingUpCard}:");
                for (int index = 0; index <= 5; index++)
                {
                    decimal diff = (counts[index + 17] * 100m / totalRuns) - (100m * TargetPercentages[startingUpCardValue][index]);
                    sb.AppendLine($"{(index == 5 ? "Bust" : (index + 17).ToString())}: {diff}");
                    variance += (diff * diff);
                }
                sb.AppendLine($"Sum of square diffs: {variance}");
                sb.AppendLine();

                // Now print ALL the bust hands.
                //BustCards.Sort();
                //foreach(var item in BustCards)
                //{
                //    sb.AppendLine(item);
                //}
            }
            else
            {
                sb.AppendLine($"The card {startingUpCard} is not supported yet.");
            }

            Log(sb.ToString());
        }

        private void UpdateTextForLabel(Label label, string newValue)
        {
            if (label.InvokeRequired)
            {
                Invoke((MethodInvoker)delegate
                {
                    label.Text = newValue;
                });
            }
        }

        private void UpdateTextForTextbox(TextBox textbox, string newValue)
        {
            if (textbox.InvokeRequired)
            {
                Invoke((MethodInvoker)delegate
                {
                    textbox.Text = newValue;
                });
            }
        }
    }
}
