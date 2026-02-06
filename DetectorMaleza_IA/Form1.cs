namespace DetectorMaleza_IA
{
    public partial class Form1 : Form
    {
        private WeedDetector _detector;

        public Form1()
        {
            InitializeComponent();
            InitializeWeedSystem();
        }

        private void InitializeWeedSystem()
        {
            try
            {
                string modelPath = "weed_unet_cwfid.onnx"; // Modelo
                if (File.Exists(modelPath))
                {
                    _detector = new WeedDetector(modelPath);
                    lblStatus.Text = "Sistema listo. Modelo cargado (CPU).";
                    lblStatus.ForeColor = Color.Green;
                }
                else
                {
                    lblStatus.Text = "Error: No se encuentra 'weed_unet_cwfid.onnx'";
                    lblStatus.ForeColor = Color.Red;
                    btnLoad.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar modelo: {ex.Message}");
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Imágenes|*.jpg;*.png;*.bmp;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ProcesarImagen(ofd.FileName);
                }
            }
        }

        private void ProcesarImagen(string path)
        {
            try
            {
                lblStatus.Text = "Procesando...";
                Application.DoEvents(); // Forzar actualización UI

                // Mostrar original
                pbOriginal.Image = Image.FromFile(path);

                // Ejecutar Inferencia
                var result = _detector.ProcessImage(path);

                // Mostrar Resultados
                pbResult.Image = result.OverlayImage;

                // Actualizar Métricas en UI
                lblMetrics.Text = $"Clasificación: {result.Classification}\n" +
                                  $"Invasión de Maleza: {result.InvasionPercentage:F2}%";

                lblInference.Text = $"Tiempo CPU: {result.InferenceTimeMs} ms";

                // Código de colores para la severidad
                if (result.InvasionPercentage < 10) lblMetrics.ForeColor = Color.Green;
                else if (result.InvasionPercentage < 40) lblMetrics.ForeColor = Color.Orange;
                else lblMetrics.ForeColor = Color.Red;

                lblStatus.Text = "Análisis completado.";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Error en procesamiento";
                MessageBox.Show(ex.ToString());
            }
        }

        // Limpieza de memoria al cerrar
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _detector?.Dispose();
            base.OnFormClosing(e);
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void lblStatus_Click(object sender, EventArgs e)
        {

        }
    }
}
