private void buttonGenerate_Click(object sender, EventArgs e)
{
    try
    {
        int N = int.Parse(textBoxSize.Text);
        int[] array = new int[N];
        Random rand = new Random();
        for (int i = 0; i < N; i++)
        {
            array[i] = rand.Next(1, 101);
            listBoxNumbers.Items.Add($"Элемент [{i}]: {array[i]}");
        }

        int max = array[0], min = array[0];
        int maxIndex = 0, minIndex = 0;

        for (int i = 1; i < N; i++)
        {
            if (array[i] > max)
            {
                max = array[i];
                maxIndex = i;
            }
            if (array[i] < min)
            {
                min = array[i];
                minIndex = i;
            }
        }

        labelResult.Text = $"Максимум: {max} (индекс {maxIndex})\nМинимум: {min} (индекс {minIndex})";
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Ошибка: {ex.Message}");
    }
}
