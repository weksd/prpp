private void buttonShift_Click(object sender, EventArgs e)
{
    string[] input = textBoxInput.Text.Split(',');
    int[] array = Array.ConvertAll(input, int.Parse);
    int last = array[array.Length - 1];
    for (int i = array.Length - 1; i > 0; i--)
    {
        array[i] = array[i - 1];
    }
    array[0] = last;

    labelShifted.Text = "Сдвинутый массив: " + string.Join(", ", array);
}
