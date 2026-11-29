namespace AxisEngine.Core.Resources.Placeholders
{
    public static class PlaceholderImages
    {
        // RGBA8, шахматка size x size, клетка cell пикселей
        public static byte[] Checker(int size, int cell,
            (byte R, byte G, byte B) a, (byte R, byte G, byte B) b)
        {
            var data = new byte[size * size * 4];

            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    var c = ((x / cell) + (y / cell)) % 2 == 0 ? a : b;
                    int i = (y * size + x) * 4;
                    data[i + 0] = c.R;
                    data[i + 1] = c.G;
                    data[i + 2] = c.B;
                    data[i + 3] = 255;
                }

            return data;
        }

        // Loading: нейтральная серая шахматка
        public static byte[] Loading() => Checker(64, 8, (170, 170, 170), (130, 130, 130));

        // Error: классическая пурпурно-чёрная шахматка
        public static byte[] Error() => Checker(64, 8, (255, 0, 255), (0, 0, 0));
    }
}
