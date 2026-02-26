private void buttonReverse_Click(object sender, EventArgs e)
{
    int[] original = new int[5];

    original[0] = int.Parse(textBox1.Text);
    original[1] = int.Parse(textBox2.Text);
    original[2] = int.Parse(textBox3.Text);
    original[3] = int.Parse(textBox4.Text);
    original[4] = int.Parse(textBox5.Text);

    int[] reversed = new int[5];
    for (int i = 0; i < 5; i++)
    {
        reversed[i] = original[4 - i];
    }

    listBoxOriginal.Items.Clear();
    listBoxReversed.Items.Clear();

    foreach (int num in original) listBoxOriginal.Items.Add(num);
    foreach (int num in reversed) listBoxReversed.Items.Add(num);
}
