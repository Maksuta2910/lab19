using System.Text;

namespace Lab19
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Очищаємо екран виводу
                txtResult.Clear();

                // Зчитуємо початковий рядок
                string originalText = txtInput.Text;

                // Перевірка на порожній ввід
                if (string.IsNullOrEmpty(originalText))
                {
                    MessageBox.Show("Будь ласка, введіть текст!", "Увага");
                    return;
                }

                txtResult.AppendText("--- ПОЧАТКОВИЙ РЯДОК ---" + Environment.NewLine);
                txtResult.AppendText(originalText + Environment.NewLine + Environment.NewLine);

                // ==========================================
                // а) Витерти з послідовності всі цифри
                // ==========================================

                StringBuilder textWithoutDigits = new StringBuilder();

                foreach (char c in originalText)
                {
                    if (!char.IsDigit(c))
                    {
                        textWithoutDigits.Append(c);
                    }
                }

                txtResult.AppendText("а) Текст без цифр:" + Environment.NewLine);
                txtResult.AppendText(textWithoutDigits.ToString() + Environment.NewLine + Environment.NewLine);


                // ==========================================
                // б) Подвоїти всі одинарні пробіли
                // ==========================================

                StringBuilder finalResult = new StringBuilder();

                for (int i = 0; i < originalText.Length; i++)
                {
                    if (originalText[i] == ' ')
                    {
                        // Перевіряємо, чи є цей пробіл "одинарним" в оригінальному тексті
                        bool isPrevSpace = (i > 0) && (originalText[i - 1] == ' ');
                        bool isNextSpace = (i < originalText.Length - 1) && (originalText[i + 1] == ' ');

                        if (!isPrevSpace && !isNextSpace)
                        {
                            // Додаємо рівно два звичайних пробіли
                            finalResult.Append("  ");
                        }
                        else
                        {
                            // Якщо поруч є ще пробіли, залишаємо як є (один)
                            finalResult.Append(' ');
                        }
                    }
                    else
                    {
                        // Усі інші символи переносимо без змін
                        finalResult.Append(originalText[i]);
                    }
                }

                txtResult.AppendText("б) Текст із подвоєними одинарними пробілами:" + Environment.NewLine);
                txtResult.AppendText(finalResult.ToString() + Environment.NewLine);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Виникла помилка: " + ex.Message, "Помилка");
            }
        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }
    }
}