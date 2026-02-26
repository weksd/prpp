private void buttonCountDuplicates_Click(object sender, EventArgs e)
{
    int[] numbers = new int[10];
    bool[] counted = new bool[10]; 
    numbers[0] = int.Parse(textBoxNum1.Text);
    numbers[1] = int.Parse(textBoxNum2.Text);

    listBoxResults.Items.Clear();

    for (int i = 0; i < 10; i++)
    {
        if (!counted[i]) 
        {
            int count = 1;
            for (int j = i + 1; j < 10; j++)
            {
                if (numbers[j] == numbers[i])
                {
                    count++;
                    counted[j] = true;
                }
            }
            listBoxResults.Items.Add($"Число {numbers[i]} встречается {count} раз(а)");
            counted[i] = true;
        }
    }
}
