
using MagniSnap;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using intelligent_scissors;

namespace MagniSnap
{
    public partial class MainForm : Form
    {
        RGBPixel[,] ImageMatrix;
        bool isLassoEnabled = false;
        Graph graph;
        List<Point> livePath = new List<Point>(); // For the yellow preview line
        Point anchorPoint; // Stores the starting point for the current segment

        public MainForm()
        {
            InitializeComponent();
            indicator_pnl.Hide();
            this.DoubleBuffered = true; 
        }

      
        private void menuButton_Click(object sender, EventArgs e)
        {
            indicator_pnl.Top = ((Control)sender).Top;
            indicator_pnl.Height = ((Control)sender).Height;
            indicator_pnl.Left = ((Control)sender).Left;
            ((Control)sender).BackColor = Color.FromArgb(37, 46, 59);
            indicator_pnl.Show();
        }

        private void menuButton_Leave(object sender, EventArgs e)
        {
            ((Control)sender).BackColor = Color.FromArgb(26, 32, 40);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void clearToolStripMenuItem_Click(object sender, EventArgs e)
        {
            livePath.Clear();
            isLassoEnabled = false;
            mainPictureBox.Refresh();
        }

       
        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog();
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                string openedFilePath = openFileDialog1.FileName;
                ImageMatrix = ImageToolkit.OpenImage(openedFilePath);
                ImageToolkit.ViewImage(ImageMatrix, mainPictureBox);

                txtWidth.Text = ImageToolkit.GetWidth(ImageMatrix).ToString();
                txtHeight.Text = ImageToolkit.GetHeight(ImageMatrix).ToString();

                
                graph = new Graph(ImageMatrix);
                livePath.Clear();
            }
        }

        
        private void btnLivewire_Click(object sender, EventArgs e)
        {
            menuButton_Click(sender, e);
            mainPictureBox.Cursor = Cursors.Cross;
            isLassoEnabled = true;
        }

        private void btnLivewire_Leave(object sender, EventArgs e)
        {
            menuButton_Leave(sender, e);
            mainPictureBox.Cursor = Cursors.Default;
            isLassoEnabled = false;
        }

       
        private void mainPictureBox_MouseClick(object sender, MouseEventArgs e)
        {
            if (!isLassoEnabled || ImageMatrix == null || graph == null)
                return;

            if (e.Button == MouseButtons.Left)
            {
                // Freeze previous live path using PathDrawer
                if (livePath.Count > 0)
                {
                    var tuplePath = new List<(int x, int y)>();
                    foreach (var p in livePath) tuplePath.Add((p.X, p.Y));
                    PathDrawer.DrawPath(ImageMatrix, tuplePath, new RGBPixel { red = 255, green = 0, blue = 0 });
                    ImageToolkit.ViewImage(ImageMatrix, mainPictureBox);
                }

                // Set new anchor
                anchorPoint = new Point(e.X, e.Y);
                graph.RunDijkstra(anchorPoint.X, anchorPoint.Y);
                livePath.Clear();
                mainPictureBox.Refresh();
            }
            else if (e.Button == MouseButtons.Right)
            {
                
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Text Files|*.txt";
                sfd.FileName = "Output.txt";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    graph.SaveGraphToFile(sfd.FileName);
                    MessageBox.Show("Graph Output Saved Successfully!");
                }
            }
        }

        private void mainPictureBox_MouseMove(object sender, MouseEventArgs e)
        {
            txtMousePosX.Text = e.X.ToString();
            txtMousePosY.Text = e.Y.ToString();

            if (!isLassoEnabled || ImageMatrix == null) return;

            // Compute shortest path
            var path = graph.BacktrackPath(anchorPoint.X, anchorPoint.Y, e.X, e.Y);

            livePath.Clear();
            foreach (var p in path)
                livePath.Add(new Point(p.x, p.y));

            
            mainPictureBox.Invalidate();
        }


        private void mainPictureBox_Paint(object sender, PaintEventArgs e)

        {
            

            if (livePath.Count > 1)
            {
                using (Pen pen = new Pen(Color.Yellow, 2))
                {
                    e.Graphics.DrawLines(pen, livePath.ToArray());
                }
            }
        }
    }
}



