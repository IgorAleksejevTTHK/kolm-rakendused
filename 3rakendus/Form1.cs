using System;
using System.Drawing;
using System.Windows.Forms;

namespace Tund7
{
    public partial class Form1 : Form
    {
        private PictureBox pictureBox;
        private CheckBox chkStretch, chkFitToPicture;
        private Button btnShow, btnClear, btnClose, btnSave, btnInvert, btnRotate;
        private TableLayoutPanel tableLayoutPanel;
        private FlowLayoutPanel flowLayoutPanelButtons;
        private FlowLayoutPanel flowLayoutPanelCheckBoxes;
        private OpenFileDialog openFileDialog;

        private FormBorderStyle previousBorderStyle;

        public Form1()
        {
            InitializeComponent();
            InitUI();
        }

        private void InitUI()
        {
            // Formi seadistamine
            this.Text = "Pildivaatur";
            this.Size = new Size(1000, 600);

            openFileDialog = new OpenFileDialog();

            // Peamine tabel
            tableLayoutPanel = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                RowCount = 2,
                ColumnCount = 2
            };
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 90));
            tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 10));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30));
            tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70));

            // PictureBox
            pictureBox = new PictureBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.Fixed3D,
                BackColor = Color.LightGray,
                SizeMode = PictureBoxSizeMode.Normal
            };
            tableLayoutPanel.SetColumnSpan(pictureBox, 2);

            // CheckBoxid
            flowLayoutPanelCheckBoxes = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.LeftToRight,
                AutoSize = true
            };

            chkStretch = new CheckBox
            {
                Text = "Venita",
                AutoSize = true,
                Enabled = false
            };
            chkStretch.CheckedChanged += ChkStretch_CheckedChanged;

            chkFitToPicture = new CheckBox
            {
                Text = "Sobita akna suurusega",
                AutoSize = true,
                Enabled = false
            };
            chkFitToPicture.CheckedChanged += ChkFitToPicture_CheckedChanged;

            flowLayoutPanelCheckBoxes.Controls.Add(chkStretch);
            flowLayoutPanelCheckBoxes.Controls.Add(chkFitToPicture);

            // Nupud
            flowLayoutPanelButtons = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.RightToLeft,
                AutoSize = true
            };

            btnShow = CreateButton("Näita", BtnShowPicture_Click);
            btnClear = CreateButton("Puhasta", BtnClearPicture_Click);
            btnClose = CreateButton("Sulge", BtnClose_Click);
            btnSave = CreateButton("Salvesta", BtnSave_Click);
            btnInvert = CreateButton("Invert", BtnInvert_Click);
            btnRotate = CreateButton("Pööra 90°", BtnRotate_Click);

            flowLayoutPanelButtons.Controls.AddRange(new Control[]
            {
                btnClose, btnRotate, btnInvert, btnSave, btnClear, btnShow
            });

            // Lisamine tabelisse
            tableLayoutPanel.Controls.Add(pictureBox, 0, 0);
            tableLayoutPanel.Controls.Add(flowLayoutPanelCheckBoxes, 0, 1);
            tableLayoutPanel.Controls.Add(flowLayoutPanelButtons, 1, 1);

            this.Controls.Add(tableLayoutPanel);

            openFileDialog.Filter = "Pildid (*.jpg;*.png;*.bmp)|*.jpg;*.png;*.bmp|Kõik failid (*.*)|*.*";
            openFileDialog.Title = "Vali pildifail";
        }

        private Button CreateButton(string text, EventHandler clickHandler)
        {
            var btn = new Button
            {
                Text = text,
                Size = new Size(100, 35),  
                BackColor = Color.LightSteelBlue,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };
            btn.Click += clickHandler;
            return btn;
        }


        private void ChkStretch_CheckedChanged(object sender, EventArgs e)
        {
            pictureBox.SizeMode = chkStretch.Checked
                ? PictureBoxSizeMode.StretchImage
                : PictureBoxSizeMode.Normal;
        }

        private void ChkFitToPicture_CheckedChanged(object sender, EventArgs e)
        {
            if (chkFitToPicture.Checked && pictureBox.Image != null)
            {
                previousBorderStyle = this.FormBorderStyle;

                Size imgSize = pictureBox.Image.Size;
                int widthDelta = this.Width - this.ClientSize.Width;
                int heightDelta = this.Height - this.ClientSize.Height;

                this.ClientSize = new Size(imgSize.Width, imgSize.Height);
                this.Width += widthDelta;
                this.Height += heightDelta;

                this.FormBorderStyle = FormBorderStyle.FixedDialog;
            }
            else if (!chkFitToPicture.Checked)
            {
                this.FormBorderStyle = previousBorderStyle;
            }
        }

        private void BtnShowPicture_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pictureBox.Image = Image.FromFile(openFileDialog.FileName);
                chkStretch.Enabled = true;
                chkFitToPicture.Enabled = true;
            }
        }

        private void BtnClearPicture_Click(object sender, EventArgs e)
        {
            pictureBox.Image = null;
            chkStretch.Enabled = false;
            chkFitToPicture.Enabled = false;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null)
            {
                MessageBox.Show("Pilt pole laaditud!", "Hoiatus",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Salvesta kui";
                saveDialog.Filter = "PNG (*.png)|*.png|JPEG (*.jpg)|*.jpg|BMP (*.bmp)|*.bmp";
                saveDialog.FileName = "pilt";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string ext = System.IO.Path.GetExtension(saveDialog.FileName).ToLower();
                    var format = System.Drawing.Imaging.ImageFormat.Png;

                    switch (ext)
                    {
                        case ".jpg": format = System.Drawing.Imaging.ImageFormat.Jpeg; break;
                        case ".bmp": format = System.Drawing.Imaging.ImageFormat.Bmp; break;
                    }

                    pictureBox.Image.Save(saveDialog.FileName, format);
                    MessageBox.Show("Pilt salvestatud!", "Valmis",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void BtnInvert_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null) return;

            Bitmap bmp = new Bitmap(pictureBox.Image);
            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    Color c = bmp.GetPixel(x, y);
                    bmp.SetPixel(x, y, Color.FromArgb(c.A, 255 - c.R, 255 - c.G, 255 - c.B));
                }
            }
            pictureBox.Image = bmp;
        }

        private void BtnRotate_Click(object sender, EventArgs e)
        {
            if (pictureBox.Image == null) return;

            Bitmap bmp = new Bitmap(pictureBox.Image);
            bmp.RotateFlip(RotateFlipType.Rotate90FlipNone);
            pictureBox.Image = bmp;
        }
    }
}
