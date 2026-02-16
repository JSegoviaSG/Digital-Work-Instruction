using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;
using System.IO;
using System.Diagnostics;

namespace Digital_Work_Instruction
{
    public partial class FormInit : Form
    {
        private string rutaRaiz = Properties.Settings.Default.RutaIni;
        public FormInit()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            RecargaDatos();
        }


        private void CmbProducto_SelectedIndexChanged(object sender, EventArgs e)
        {
            CmbOperacion.Items.Clear();

            if(CmbProducto.SelectedItem != null)
            {
                string nombreCarpeta = CmbProducto.SelectedItem.ToString();
                string rutaCompleta = Path.Combine(rutaRaiz, nombreCarpeta);

                if (Directory.Exists(rutaCompleta))
                {
                    string[] subCarpetas = Directory.GetDirectories (rutaCompleta);
                    foreach(string sub in subCarpetas)
                    {
                        CmbOperacion.Items.Add (Path.GetFileName(sub));
                    }
                }
            }
        }

        private void CmbOperacion_SelectedIndexChanged(object sender, EventArgs e)
        {
            CmbInstructivo.Items.Clear();

            if(CmbProducto.SelectedItem != null && CmbOperacion.SelectedItem != null)
            {
                string nombreCarpeta = CmbProducto.SelectedItem.ToString();
                string subCarpeta = CmbOperacion.SelectedItem.ToString();
                string rutaSubCompleta = Path.Combine(rutaRaiz, nombreCarpeta, subCarpeta);

                if (Directory.Exists(rutaSubCompleta))
                {
                    string[] archivos = Directory.GetFiles(rutaSubCompleta);
                    foreach (string archivo in archivos)
                    {
                        string ext = Path.GetExtension(archivo).ToLower();
                        if (ext == ".pdf" || ext == ".doc" || ext == ".docx")
                        {
                            CmbInstructivo.Items.Add(Path.GetFileName(archivo));
                        }
                    }
                }
            }
        }

        private void CmbInstructivo_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void BtnAbrir_Click(object sender, EventArgs e)
        {
            if (CmbProducto.SelectedItem != null && CmbOperacion.SelectedItem != null && CmbInstructivo.SelectedItem != null)
            {
                string nombreCarpeta = CmbProducto.SelectedItem.ToString();
                string subCarpeta = CmbOperacion.SelectedItem.ToString();
                string archivo = CmbInstructivo.SelectedItem.ToString();

                string rutaArchivo = Path.Combine(rutaRaiz, nombreCarpeta, subCarpeta, archivo);

                try
                {
                    Process.Start(new ProcessStartInfo()
                    {
                        FileName = rutaArchivo,
                        UseShellExecute = true,
                    });
                }
                catch (Exception ex) { MessageBox.Show("Error al abrir el archivo: " + ex.Message); }
            }
            else
            {
                MessageBox.Show("Por favor rellenar los campos.");
            } 
        }

        private void LblConfig_DoubleClick(object sender, EventArgs e)
        {
            FormRuta formRuta = new FormRuta(this);
            formRuta.ShowDialog();
            rutaRaiz = Properties.Settings.Default.RutaIni;
            RecargaDatos();
            
        }

        public string RutaRaiz
        {
            get => rutaRaiz;
            set
            {
                rutaRaiz = value;
                RecargaDatos();
            }
         
        }
        public void RecargaDatos()
        {
            CmbProducto.Text = "";
            CmbOperacion.Text = "";
            CmbInstructivo.Text = "";

            CmbProducto.Items.Clear();
            CmbOperacion.Items.Clear();
            CmbInstructivo.Items.Clear();
            CmbProducto.Focus();

            if (Directory.Exists(rutaRaiz))
            {
                string[] carpetas = Directory.GetDirectories(rutaRaiz);
                foreach (string carpeta in carpetas)
                {
                    CmbProducto.Items.Add(Path.GetFileName(carpeta));
                }
            }
            else
            {
                MessageBox.Show("La ruta inicial no existe.");
            }

        }
    }
}
