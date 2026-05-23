using Newtonsoft.Json;

using Zachet_23._05._26.Classes;
using Zachet_23._05._26.Forms;

namespace Zachet_23._05._26
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void AddFilebutton_Click(object sender, EventArgs e)
        {
            var openFileDialog = new OpenFileDialog();
            var result = openFileDialog.ShowDialog();
            if (result == DialogResult.OK)
            {
                try
                {
                    string filePath = openFileDialog.FileName!;
                    string jsonText = File.ReadAllText(filePath);
                    Root data = JsonConvert.DeserializeObject<Root>(jsonText)!;

                    gridViewOfNotes.DataSource = data;
                }
                catch (System.Xml.XmlException)
                {
                    MessageBox.Show("Неправильный файл!", "ОШИБКА", MessageBoxButtons.OK);
                }
                catch (FormatException)
                {
                    MessageBox.Show("Неправильный файл!", "ОШИБКА", MessageBoxButtons.OK);
                }
                catch (DirectoryNotFoundException)
                {
                    MessageBox.Show("Файл не найден!", "ОШИБКА", MessageBoxButtons.OK);
                }
                catch (Newtonsoft.Json.JsonReaderException)
                {
                    MessageBox.Show("Неправильный файл!", "ОШИБКА", MessageBoxButtons.OK);
                }
            }
        }

        private void addButton_Click(object sender, EventArgs e)
        {
            var form = new AddForm();
            this.Hide();
            form.ShowDialog();
        }
    }
}
