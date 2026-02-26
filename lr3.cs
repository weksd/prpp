private void buttonCount_Click(object sender, EventArgs e)
{
    Random rand = new Random();
    int[] array = new int[15];
    int evenCount = 0, oddCount = 0;
    for (int i = 0; i < 15; i++)
    {
        array[i] = rand.Next(10, 51);
        listBoxArray.Items.Add(array[i]);
    }
    foreach (int num in array)
    {
        if (num % 2 == 0)
            evenCount++;
        else
            oddCount++;
    }

    labelCounts.Text = $"Чётных: {evenCount}, Нечётных: {oddCount}";
}
