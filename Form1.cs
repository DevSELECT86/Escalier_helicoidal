using System;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using System.Reflection;
using System.Drawing.Imaging;
using System.Runtime;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.VisualBasic.Devices;


namespace Yaris_Swap
{
    public partial class Form1 : Form
    {
        string save = "";
        string exePath;

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        public Form1()
        {
            InitializeComponent();
            explidiainte.Text = "II    " + "2x (Ø du fut/2 + Bord de sécurité + Passage)";
            expliangle.Text = "II    " + "Angle de rotation total / Nombre de marches";
            explidiametr.Text = "II    " + "2x (Ø du fut/2 + Bord de sécurité + 0.7x Passage)";
            expligiron.Text = "II    " + "Ø ligne de foulée x sin(Angle entre marches/2)";
            explihtmarche.Text = "II    " + "Hauteur totale / Nombre de marches";
            expliblondel.Text = "II    " + "2x Hauteur de marche + Giron sur ligne de foulée";
            expligironmax.Text = "II    " + "Ø intérieur x sin(Angle entre marches/2)";
            expliechappee.Text = "II    " + "Hauteur de marche x 360/Angle entre marches - Epaisseur de marche";

        }

        private void calcul()
        {


            // REMPLACEMENT DU POINT PAR UNE VIRGULE
            hauteur.Text = hauteur.Text.Replace(".", ",");
            fut.Text = fut.Text.Replace(".", ",");
            marche.Text = marche.Text.Replace(".", ",");
            angle.Text = angle.Text.Replace(".", ",");
            passage.Text = passage.Text.Replace(".", ",");
            bord.Text = bord.Text.Replace(".", ",");
            epaisseur.Text = epaisseur.Text.Replace(".", ",");


            // COULEURS D'ORIGINE
            htmarche.BackColor = Color.Gainsboro;
            giron.BackColor = Color.Gainsboro;
            blondel.BackColor = Color.Gainsboro;
            gironmax.BackColor = Color.Gainsboro;
            echappee.BackColor = Color.Gainsboro;


            // CREATION DECIMALES
            decimal ht = Convert.ToDecimal(hauteur.Text);
            decimal mc = Convert.ToDecimal(marche.Text);
            decimal ang = Convert.ToDecimal(angle.Text);
            decimal passag = Convert.ToDecimal(passage.Text);
            decimal bor = Convert.ToDecimal(bord.Text);
            decimal fu = Convert.ToDecimal(fut.Text);
            decimal epaisseu = Convert.ToDecimal(epaisseur.Text);

            // HAUTEUR MARCHE
            decimal htmarch = ht / mc;
            if (htmarch - Math.Round(htmarch, 2) == 0)
            {
                if (htmarch >= 240 || htmarch <= 160)
                { htmarche.BackColor = Color.LightCoral; }
                else
                { htmarche.BackColor = Color.LightGreen; }
                htmarche.Text = htmarch.ToString(".##");
            }
            else
            {
                if (htmarch >= 240 || htmarch <= 160)
                { htmarche.BackColor = Color.LightCoral; }
                else
                { htmarche.BackColor = Color.LightGreen; }
                htmarche.Text = "~ " + htmarch.ToString(".##");
            }
            explihtmarche.Text = "II    " + hauteur.Text + "/" + marche.Text;

            // ANGLE ENTRE MARCHES               
            decimal angleentremarch = ang / mc;
            if (angleentremarch - Math.Round(angleentremarch, 2) == 0)
            {
                angleentremarche.Text = angleentremarch.ToString(".##");
            }
            else
            {
                angleentremarche.Text = "~ " + angleentremarch.ToString(".##");

            }
            expliangle.Text = "II    " + angle.Text + "/" + marche.Text;

            // Ø DU GIRON
            decimal diametr = 2 * (7 * passag / 10 + fu / 2 + bor);
            if (diametr - Math.Round(diametr, 2) == 0)
            {
                diametre.Text = diametr.ToString(".##");
            }
            else
            {
                diametre.Text = "~ " + diametr.ToString(".##");
            }
            explidiametr.Text = "II    " + "2 x (0.7 x " + passage.Text + " + " + fut.Text + "/2 + " + bord.Text + ")";

            // DIAMETRE INTERIEUR
            decimal interieu = 2 * (fu / 2 + bor + passag);
            if (interieu - Math.Round(interieu, 2) == 0)
            {
                interieur.Text = interieu.ToString(".##");
            }
            else
            {
                interieur.Text = "~ " + interieu.ToString(".##");
            }
            explidiainte.Text = "II    " + "2 x (" + fut.Text + "/2 + " + bord.Text + " + " + passage.Text + ")";

            // GIRON
            decimal sinus = Convert.ToDecimal(Math.PI) * angleentremarch / 180;
            decimal giro = diametr * Convert.ToDecimal(Math.Sin(Convert.ToDouble(sinus) / 2));
            if (giro - Math.Round(giro, 2) == 0)
            {
                if (giro >= 210 && giro <= 270)
                { giron.BackColor = Color.LightGreen; }
                else
                { giron.BackColor = Color.LightCoral; }
                giron.Text = giro.ToString(".##");
            }
            else
            {
                if (giro >= 210 && giro <= 270)
                { giron.BackColor = Color.LightGreen; }
                else
                { giron.BackColor = Color.LightCoral; }
                giron.Text = "~ " + giro.ToString(".##");
            }
            expligiron.Text = "II    " + diametre.Text + " x sin(" + angleentremarche.Text + "/2)";

            // GIRON MAX
            decimal giroma = interieu * Convert.ToDecimal(Math.Sin(Convert.ToDouble(sinus) / 2));
            if (giroma - Math.Round(giro, 2) == 0)
            {
                if (giro <= 480)
                { gironmax.BackColor = Color.LightGreen; }
                else
                { gironmax.BackColor = Color.LightCoral; }
                gironmax.Text = giroma.ToString(".##");
            }
            else
            {
                if (giroma <= 480)
                { gironmax.BackColor = Color.LightGreen; }
                else
                { gironmax.BackColor = Color.LightCoral; }
                gironmax.Text = "~ " + giroma.ToString(".##");
            }
            expligironmax.Text = "II    " + interieur.Text + " x sin(" + angleentremarche.Text + "/2)";


            // BLONDEL
            decimal blonde = 2 * htmarch + giro;
            if (blonde - Math.Round(blonde, 1) == 0)
            {
                if (blonde <= 600 || blonde >= 660)
                { blondel.BackColor = Color.LightCoral; }
                else
                { blondel.BackColor = Color.LightGreen; }

                blondel.Text = blonde.ToString(".#");
            }
            else
            {
                if (blonde <= 600 || blonde >= 660)
                { blondel.BackColor = Color.LightCoral; }
                else
                { blondel.BackColor = Color.LightGreen; }

                blondel.Text = "~ " + blonde.ToString(".#");
            }
            expliblondel.Text = "II    " + "2 x " + htmarche.Text + " + " + giron.Text;

            // Echappée
            decimal Nbredemarcheechappe = Math.Floor(360 / angleentremarch) * htmarch - epaisseu;
            if (Nbredemarcheechappe - Math.Round(Nbredemarcheechappe, 2) == 0)
            {
                echappee.Text = Nbredemarcheechappe.ToString(".##");
            }
            else
            {
                echappee.Text = "~ " + Nbredemarcheechappe.ToString(".##");
            }
            expliechappee.Text = "II    " + hauteur.Text + " x 360/" + angleentremarche.Text + " - " + epaisseur.Text;

        }

        private void button2_Click(object sender, EventArgs e)
        {
            explidiainte.Text = "II    " + "2x (Ø du fut/2 + Bord de sécurité + Passage)";
            expliangle.Text = "II    " + "Angle de rotation total / Nombre de marches";
            explidiametr.Text = "II    " + "2x (Ø du fut/2 + Bord de sécurité + 0.7x Passage)";
            expligiron.Text = "II    " + "Ø ligne de foulée x sin(Angle entre marches/2)";
            explihtmarche.Text = "II    " + "Hauteur totale / Nombre de marches";
            expliblondel.Text = "II    " + "2x Hauteur de marche + Giron sur ligne de foulée";
            expligironmax.Text = "II    " + "Ø intérieur x sin(Angle entre marches/2)";
            expliechappee.Text = "II    " + "Hauteur de marche x 360/Angle entre marches - Epaisseur de marche";

            interieur.Text = "";
            angleentremarche.Text = "";
            diametre.Text = "";
            giron.Text = "";
            htmarche.Text = "";
            blondel.Text = "";
            gironmax.Text = "";
            echappee.Text = "";

            htmarche.BackColor = Color.Gainsboro;
            giron.BackColor = Color.Gainsboro;
            blondel.BackColor = Color.Gainsboro;
            gironmax.BackColor = Color.Gainsboro;
            echappee.BackColor = Color.Gainsboro;

            // CONTROLE DE CASE VIDE
            if (String.IsNullOrEmpty(hauteur.Text))
            {
                MessageBox.Show("Il manque la hauteur totale.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(fut.Text))
            {
                MessageBox.Show("Il manque le diamètre du fut.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(marche.Text))
            {
                MessageBox.Show("Il manque le nombre de marches.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(angle.Text))
            {
                MessageBox.Show("Il manque angle de rotation total.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(passage.Text))
            {
                MessageBox.Show("Il manque la distance de passage.\n\r(généralement 900)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(bord.Text))
            {
                MessageBox.Show("Il manque le bord de sécurité.\n\r(généralement entre 20 et 50)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(epaisseur.Text))
            {
                MessageBox.Show("Il manque l'épaisseur de la marche.)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }

            calcul();
            fichierencours.ForeColor = Color.Red;
            fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
            Imprim.Enabled = true;


        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            OFD1.Filter = "Données|*.EH";
            OFD1.FileName = "";
            OFD1.Title = "Chargement de données";
            OFD1.ShowDialog();
            if (OFD1.FileName != "")
            {
                Imprim.Enabled = true;
                StreamReader sr = new StreamReader(OFD1.FileName);
                hauteur.Text = sr.ReadLine();
                fut.Text = sr.ReadLine();
                bord.Text = sr.ReadLine();
                marche.Text = sr.ReadLine();
                angle.Text = sr.ReadLine();
                passage.Text = sr.ReadLine();
                epaisseur.Text = sr.ReadLine();
                sr.Close();
                if (epaisseur.Text == "")
                { epaisseur.Text = "0"; }
                calcul();
                fichierencours.ForeColor = Color.Blue;
                save = Path.GetFileName(OFD1.FileName);
                //fichierencours.Text = save;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save);
                return;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

            htmarche.BackColor = Color.Gainsboro;
            giron.BackColor = Color.Gainsboro;
            blondel.BackColor = Color.Gainsboro;
            gironmax.BackColor = Color.Gainsboro;
            echappee.BackColor = Color.Gainsboro;

            // CONTROLE DE CASE VIDE
            if (String.IsNullOrEmpty(hauteur.Text))
            {
                MessageBox.Show("Il manque la hauteur totale.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(fut.Text))
            {
                MessageBox.Show("Il manque le diamètre du fut.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(marche.Text))
            {
                MessageBox.Show("Il manque le nombre de marches.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(angle.Text))
            {
                MessageBox.Show("Il manque angle de rotation total.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(passage.Text))
            {
                MessageBox.Show("Il manque la distance de passage.\n\r(généralement 900)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(bord.Text))
            {
                MessageBox.Show("Il manque le bord de sécurité.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(epaisseur.Text))
            {
                MessageBox.Show("Il manque l'épaisseur de la marche.\n\r(généralement entre 20 et 50)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = save;
            saveFileDialog1.Filter = "Données|*.EH";
            saveFileDialog1.Title = "Sauvegarder les données";
            saveFileDialog1.ShowDialog();
            if (saveFileDialog1.FileName != "")
            {
                interieur.Text = "";
                angleentremarche.Text = "";
                diametre.Text = "";
                giron.Text = "";
                htmarche.Text = "";
                blondel.Text = "";
                gironmax.Text = "";
                echappee.Text = "";
                calcul();
                System.IO.FileStream fs = (System.IO.FileStream)saveFileDialog1.OpenFile();
                StreamWriter sr = new StreamWriter(fs);
                sr.WriteLine(hauteur.Text);
                sr.WriteLine(fut.Text);
                sr.WriteLine(bord.Text);
                sr.WriteLine(marche.Text);
                sr.WriteLine(angle.Text);
                sr.WriteLine(passage.Text);
                sr.WriteLine(epaisseur.Text);
                sr.Close();
                fs.Close();
                save = Path.GetFileName(saveFileDialog1.FileName);
                fichierencours.ForeColor = Color.Blue;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save);
                return;

            }
            else
            {
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                return;
            }


        }



        private void Impri_Click_1(object sender, EventArgs e)
        {
            // CONTROLE DE CASE VIDE
            if (String.IsNullOrEmpty(hauteur.Text))
            {
                MessageBox.Show("Il manque la hauteur totale.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(fut.Text))
            {
                MessageBox.Show("Il manque le diamètre du fut.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(marche.Text))
            {
                MessageBox.Show("Il manque le nombre de marches.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(angle.Text))
            {
                MessageBox.Show("Il manque angle de rotation total.", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(passage.Text))
            {
                MessageBox.Show("Il manque la distance de passage.\n\r(généralement 900)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(bord.Text))
            {
                MessageBox.Show("Il manque le bord de sécurité.\n\r(généralement entre 20 et 50)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }
            if (String.IsNullOrEmpty(epaisseur.Text))
            {
                MessageBox.Show("Il manque l'épaisseur de la marche.)", "Erreur donnée",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
                fichierencours.ForeColor = Color.Red;
                fichierencours.Text = System.IO.Path.GetFileNameWithoutExtension(save) + "     !! ATTENTION, données non sauvegardées !!";
                Imprim.Enabled = false;
                return;
            }


            DialogResult result;
            result = MessageBox.Show("Lancer l'impression ?\n\rSi oui, ATTENDRE quelques secondes avant de réutiiser le logiciel après validation.", "Validation d'impression", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                Bitmap captureBitmap = new Bitmap(this.Width, this.Height, PixelFormat.Format32bppArgb);
                Rectangle captureRectangle = this.Bounds;
                Graphics captureGraphics = Graphics.FromImage(captureBitmap);
                captureGraphics.CopyFromScreen(captureRectangle.Left, captureRectangle.Top, 0, 0, captureRectangle.Size);
                exePath = Application.StartupPath;
                captureBitmap.Save(Path.Combine(exePath, System.IO.Path.GetFileNameWithoutExtension(save) + ".jpg"), ImageFormat.Jpeg);
                PrintDocument pd = new PrintDocument();
                pd.PrintPage += PrintPage;
                pd.DefaultPageSettings.Landscape = true;
                pd.Print();
            }

        }

        private void PrintPage(object o, PrintPageEventArgs e)
        {
            System.Drawing.Image img = System.Drawing.Image.FromFile(Path.Combine(exePath, System.IO.Path.GetFileNameWithoutExtension(save) + ".jpg"));
            Point loc = new Point(-15, 0);
            e.Graphics.DrawImage(img, e.MarginBounds);

        }

    }
}



