using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using Ookii.Dialogs.WinForms;

namespace Digital_Work_Instruction
{
    public partial class FormRuta : Form
    {
        private readonly Properties.Settings settings = Properties.Settings.Default;
        private FormInit forminit;
        public event EventHandler RutaActualizada;
        public FormRuta(FormInit forminitRef)
        {
            InitializeComponent();
            forminit = forminitRef;
        }

        private void FormRuta_Load(object sender, EventArgs e)
        {
            TxtRuta.Enabled = false;
            TxtRuta.Text = settings.RutaIni;
        }

        private void BtnRuta_Click(object sender, EventArgs e)
        {
            VistaFolderBrowserDialog folderBrowser = new VistaFolderBrowserDialog();
            folderBrowser.Description = "Seleccion de Carpeta";
            folderBrowser.UseDescriptionForTitle = true;
            folderBrowser.ShowNewFolderButton = false;

            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                TxtRuta.Text = folderBrowser.SelectedPath;
            }
        }

        private void BtnGuardar_Click(object sender, EventArgs e)
        {
            string rutaNueva = TxtRuta.Text;

            if (Directory.Exists(rutaNueva))
            {
                settings.RutaIni = rutaNueva;
                settings.Save();
                MessageBox.Show("Se guardo correctamente la nueva ubicacion.");

                forminit.RutaRaiz = rutaNueva;
                this.Close();
            }
        }

        private void BtnEditar_Click(object sender, EventArgs e)
        {
            TxtRuta.Enabled = true;
        }
    }
}
