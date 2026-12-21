
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Aydan_Bonus_Hefte12
{
    public partial class Form1 : Form
    {
        private readonly List<Student> _students = new List<Student>();

        private readonly HashSet<string> _emails =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public Form1()
        {
            InitializeComponent();

            btnLoad.Click += btnLoad_Click;

            dgvStudents.AutoGenerateColumns = false;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersVisible = false;
            dgvStudents.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvStudents.Columns.Add("Name", "Ad");
            dgvStudents.Columns.Add("Age", "Yaş");
            dgvStudents.Columns.Add("Email", "E-poçt");
        }

        public Student Validate(StudentDto dto)
        {
            if (dto == null)
            {
                throw new ArgumentException("Element boşdur.");
            }

            if (String.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("E-poçt boş ola bilməz.");
            }

            int age;

            if (!Int32.TryParse(dto.Age, out age) ||
                age < 16 || age > 60)
            {
                throw new InvalidAgeException(
                    "Yaş 16–60 aralığında tam ədəd olmalıdır.");
            }

            string email = dto.Email.Trim();

            if (_emails.Contains(email))
            {
                throw new DuplicateEmailException(
                    "Təkrarlanan e-poçt: " + email);
            }

            Student student = new Student
            {
                Name = dto.Name,
                Age = age,
                Email = email
            };

            _emails.Add(email);

            return student;
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            dgvStudents.Rows.Clear();
            lstErrors.Items.Clear();
            _students.Clear();
            _emails.Clear();

            btnLoad.Enabled = false;

            try
            {
                string filePath = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory,
                    "students.json");

                string json;

                using (StreamReader reader = new StreamReader(filePath))
                {
                    json = reader.ReadToEnd();
                }

                List<StudentDto> studentDtos =
                    JsonConvert.DeserializeObject<List<StudentDto>>(json);

                if (studentDtos == null)
                {
                    lblStatus.Text =
                        "JSON tələbə siyahısı qaytarmadı.";
                    return;
                }

                for (int i = 0; i < studentDtos.Count; i++)
                {
                    try
                    {
                        Student student = Validate(studentDtos[i]);

                        _students.Add(student);

                        dgvStudents.Rows.Add(
                            student.Name,
                            student.Age,
                            student.Email);
                    }
                    catch (InvalidAgeException ex)
                    {
                        lstErrors.Items.Add(
                            String.Format("Element {0}: {1}",
                            i + 1, ex.Message));
                    }
                    catch (DuplicateEmailException ex)
                    {
                        lstErrors.Items.Add(
                            String.Format("Element {0}: {1}",
                            i + 1, ex.Message));
                    }
                    catch (ArgumentException ex)
                    {
                        lstErrors.Items.Add(
                            String.Format("Element {0}: {1}",
                            i + 1, ex.Message));
                    }
                }

                lblStatus.Text = String.Format(
                    "Yükləndi: {0} düzgün, {1} xətalı element.",
                    _students.Count,
                    lstErrors.Items.Count);
            }
            catch (FileNotFoundException)
            {
                lblStatus.Text = "students.json faylı tapılmadı.";

                MessageBox.Show(
                    this,
                    "students.json faylı tapılmadı.",
                    "Fayl xətası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                lblStatus.Text = "JSON faylında xəta var.";

                MessageBox.Show(
                    this,
                    "JSON faylını oxumaq mümkün olmadı:\n" + ex.Message,
                    "JSON xətası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                btnLoad.Enabled = true;
            }
        }
    }
}
