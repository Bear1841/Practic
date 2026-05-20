class Program
{
    static void Main()
    {

        Console.WriteLine("Введите координату х.");
        float x = float.Parse(Console.ReadLine());
        Console.WriteLine("Введите координату y.");
        float y = float.Parse(Console.ReadLine());
        Console.WriteLine("Введите ширину.");
        float sh = float.Parse(Console.ReadLine());
        Console.WriteLine("Введите длину.");
        float v = float.Parse(Console.ReadLine());

        Rectangle Rectangle1 = new(x, y, sh, v);
        Rectangle1.Show();

    }
}


public class Rectangle
{
    float x;
    float y;
    float width;
    float height;
    public Rectangle(float x, float y, float width, float height)
    {
        if (width <= 0 || height <= 0)
            throw new ArgumentException("Ширина и длина не может быть меньше или равны 0");
        this.x = x;
        this.y = y;
        this.width = width;
        this.height = height;
    }
    public float X
    {
        get { return x; }
        private set { }
    }
    public float Y
    {
        get { return y; }
        private set { }
    }
    public float Width
    {
        get { return width; }
        private set { }
    }
    public float Height
    {
        get { return height; }
        private set { }
    }
    public float Perimetr
    {
        get { return (height + width) * 2; }
        private set { }
    }
    public float Square
    {
        get { return height * width; }
        private set { }
    }
    public void Show()
    {
        Console.WriteLine($"Координата х : {X}, \nКоордината y : {Y}, \nШирина : {Width}, \nВысота : {Height}, \nПериметр : {Perimetr}, \nПлощадь : {Square}. ");
    }
}
