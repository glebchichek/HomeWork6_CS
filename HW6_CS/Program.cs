using System.Xml;

namespace HW6_CS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("//1");
            Console.WriteLine("=== Тестирование класса Матрица ===\n");

            Matrix m1 = new Matrix(new int[,] { { 1, 2 }, { 3, 4 } });
            Matrix m2 = new Matrix(new int[,] { { 5, 6 }, { 7, 8 } });

            Console.WriteLine("Матрица 1:");
            m1.Print();
            Console.WriteLine("\nМатрица 2:");
            m2.Print();

            Console.WriteLine("\nСложение матриц:");
            Matrix sum = m1 + m2;
            sum.Print();

            Console.WriteLine("\nВычитание матриц:");
            Matrix diff = m1 - m2;
            diff.Print();

            Console.WriteLine("\nУмножение матрицы 1 на 2:");
            Matrix multByNum = m1 * 2;
            multByNum.Print();

            Console.WriteLine("\nУмножение матриц:");
            Matrix product = m1 * m2;
            product.Print();

            Console.WriteLine($"\nМаксимум в матрице 1: {m1.FindMax()}");
            Console.WriteLine($"Минимум в матрице 1: {m1.FindMin()}");

            Console.WriteLine($"\nЭлемент [0,1] матрицы 1: {m1[0, 1]}");

            Console.WriteLine($"\nМатрицы равны: {m1 == m2}");
            Console.WriteLine($"Матрицы не равны: {m1 != m2}");


            //2
            Console.WriteLine("//2");
            BookList myBooks = new BookList();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n=== Менеджер списка книг ===");
                Console.WriteLine("1. Добавить книгу");
                Console.WriteLine("2. Удалить книгу");
                Console.WriteLine("3. Найти книгу");
                Console.WriteLine("4. Показать все книги");
                Console.WriteLine("5. Показать непрочитанные книги");
                Console.WriteLine("6. Отметить книгу как прочитанную");
                Console.WriteLine("7. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        AddBookMenu(myBooks);
                        break;
                    case "2":
                        RemoveBookMenu(myBooks);
                        break;
                    case "3":
                        FindBookMenu(myBooks);
                        break;
                    case "4":
                        myBooks.ShowAllBooks();
                        break;
                    case "5":
                        myBooks.ShowUnreadBooks();
                        break;
                    case "6":
                        MarkAsReadMenu(myBooks);
                        break;
                    case "7":
                        exit = true;
                        Console.WriteLine("До свидания!");
                        break;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }

        }
        static void AddBookMenu(BookList list)
        {
            Console.Write("Введите название книги: ");
            string title = Console.ReadLine();
            Console.Write("Введите автора: ");
            string author = Console.ReadLine();
            Console.Write("Введите год издания: ");
            if (int.TryParse(Console.ReadLine(), out int year))
            {
                list.AddBook(title, author, year);
            }
            else
            {
                Console.WriteLine("Неверный формат года!");
            }
        }

        static void RemoveBookMenu(BookList list)
        {
            Console.Write("Введите название книги для удаления: ");
            string title = Console.ReadLine();
            list.RemoveBook(title);
        }

        static void FindBookMenu(BookList list)
        {
            Console.Write("Введите название книги для поиска: ");
            string title = Console.ReadLine();
            Book book = list.FindBook(title);
            if (book != null)
            {
                Console.WriteLine($"Книга найдена: {book}");
            }
            else
            {
                Console.WriteLine("Книга не найдена.");
            }
        }

        static void MarkAsReadMenu(BookList list)
        {
            Console.Write("Введите название прочитанной книги: ");
            string title = Console.ReadLine();
            list.MarkAsRead(title);
        }
    }


    class Matrix
    {
        int[,] matrix;
        int _rows;
        int _cols;
        private static Random rnd = new Random();
        public int Rows { get; set; }
        public int Cols { get; set; } 
        public Matrix()
        {
            matrix = new int[5, 5];
            GenerateMatrix();
        }
        public Matrix(int rows, int cols)
        {
            _rows=rows;
            _cols=cols;
            matrix= new int[_rows, _cols];
            GenerateMatrix();
        }
        public Matrix(int[,] array)
        {
            _rows = array.GetLength(0);
            _cols = array.GetLength(1);
            matrix = new int[_rows, _cols];
            Array.Copy(array, matrix, array.Length);
        }
        private void GenerateMatrix()
        {
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    matrix[i, j] = rnd.Next(0, 16);
                }
            }
        }
        public void Input()
        {
            Console.WriteLine($"Введите элементы матрицы {_rows}x{_cols}:");
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    Console.Write($"[{i},{j}] = ");
                    matrix[i, j] = int.Parse(Console.ReadLine());
                }
            }
        }
        public int this[int i, int j]
        {
            get
            {
                if (i < 0 || i >= _rows || j < 0 || j >= _cols)
                    throw new IndexOutOfRangeException("Индекс вне границ матрицы");
                return matrix[i, j];
            }
            set
            {
                if (i < 0 || i >= _rows || j < 0 || j >= _cols)
                    throw new IndexOutOfRangeException("Индекс вне границ матрицы");
                matrix[i, j] = value;
            }
        }
        public void Print()
        {
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    Console.Write($"{matrix[i, j],5} ");
                }
                Console.WriteLine();
            }
        }
        public int FindMax()
        {
            int max = matrix[0, 0];
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    if (matrix[i, j] > max)
                        max = matrix[i, j];
                }
            }
            return max;
        }
        public int FindMin()
        {
            int min = matrix[0, 0];
            for (int i = 0; i < _rows; i++)
            {
                for (int j = 0; j < _cols; j++)
                {
                    if (matrix[i, j] < min)
                        min = matrix[i, j];
                }
            }
            return min;
        }
        public static Matrix operator +(Matrix m1, Matrix m2)
        {
            if (m1._rows != m2._rows || m1._cols != m2._cols)
                throw new InvalidOperationException("Матрицы должны быть одинакового размера для сложения");

            Matrix neu= new Matrix(m1._rows,m1._cols);
            for (int i = 0; i < m1._rows; i++)
            {
                for (int j = 0; j < m1._cols; j++)
                {
                    neu[i, j] = m1[i, j] + m2[i, j];
                }
            }
            return neu;
        }
        public static Matrix operator -(Matrix m1, Matrix m2)
        {
            if (m1._rows != m2._rows || m1._cols != m2._cols)
                throw new InvalidOperationException("Матрицы должны быть одинакового размера для вычитания");

            Matrix neu = new Matrix(m1._rows, m1._cols);
            for (int i = 0; i < m1._rows; i++)
            {
                for (int j = 0; j < m1._cols; j++)
                {
                    neu[i, j] = m1[i, j] - m2[i, j];
                }
            }
            return neu;
        }
        public static Matrix operator *(Matrix m1, Matrix m2)
        {
            if (m1._rows != m2._rows || m1._cols != m2._cols)
                throw new InvalidOperationException("Матрицы должны быть одинакового размера для умножения");

            Matrix neu = new Matrix(m1._rows, m1._cols);
            for (int i = 0; i < m1._rows; i++)
            {
                for (int j = 0; j < m1._cols; j++)
                {
                    neu[i, j] = m1[i, j] * m2[i, j];
                }
            }
            return neu;
        }
        public static Matrix operator *(Matrix m1, int mult)
        {

            Matrix neu = new Matrix(m1._rows, m1._cols);
            for (int i = 0; i < m1._rows; i++)
            {
                for (int j = 0; j < m1._cols; j++)
                {
                    neu[i, j] = m1[i, j] * mult;
                }
            }
            return neu;
        }
        public static bool operator ==(Matrix m1, Matrix m2)
        {
            if (m1._rows != m2._rows || m1._cols != m2._cols)
                return false;

            for (int i = 0; i < m1._rows; i++)
            {
                for (int j = 0; j < m1._cols; j++)
                {
                    if (m1[i, j] != m2[i, j])
                        return false;
                }
            }
            return true;
        }
        public static bool operator !=(Matrix m1, Matrix m2)
        {
            if (m1._rows != m2._rows || m1._cols != m2._cols)
                return true;

            for (int i = 0; i < m1._rows; i++)
            {
                for (int j = 0; j < m1._cols; j++)
                {
                    if (m1[i, j] != m2[i, j])
                        return true;
                }
            }
            return false;
        }
        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Matrix other = (Matrix)obj;
            return this == other;
        }

        public override int GetHashCode()
        {
            int hash = 17;
            hash = hash * 23 + _rows.GetHashCode();
            hash = hash * 23 + _cols.GetHashCode();
            return hash;
        }
    }

    class Book
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int Year { get; set; }
        public bool IsRead { get; set; }

        public Book() { }

        public Book(string title, string author, int year, bool isRead = false)
        {
            Title = title;
            Author = author;
            Year = year;
            IsRead = isRead;
        }

        public override string ToString()
        {
            string readStatus = IsRead ? "Прочитано" : "Не прочитано";
            return $"\"{Title}\" {Author} ({Year}) - {readStatus}";
        }
        public static bool operator ==(Book b1, Book b2)
        {
            if (ReferenceEquals(b1, null) || ReferenceEquals(b2, null))
                return ReferenceEquals(b1, b2);

            return b1.Title == b2.Title && b1.Author == b2.Author;
        }

        public static bool operator !=(Book b1, Book b2)
        {
            return !(b1 == b2);
        }

        public override bool Equals(object obj)
        {
            if (obj == null || GetType() != obj.GetType())
                return false;

            Book other = (Book)obj;
            return this == other;
        }

        public override int GetHashCode()
        {
            return (Title + Author).GetHashCode();
        }
    }

    class BookList
    {
        private List<Book> _books = new List<Book>();
        public int Count
        {
            get { return _books.Count; }
        }
        public Book this[int index]
        {
            get
            {
                if (index < 0 || index >= _books.Count)
                    throw new IndexOutOfRangeException("Индекс вне диапазона");
                return _books[index];
            }
            set
            {
                if (index < 0 || index >= _books.Count)
                    throw new IndexOutOfRangeException("Индекс вне диапазона");
                _books[index] = value;
            }
        }
        public Book this[string title]
        {
            get
            {
                return _books.Find(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
            }
        }
        public void AddBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (_books.Contains(book))
            {
                Console.WriteLine("Эта книга уже есть в списке!");
                return;
            }

            _books.Add(book);
            Console.WriteLine($"Книга \"{book.Title}\" добавлена в список.");
        }
        public void AddBook(string title, string author, int year)
        {
            AddBook(new Book(title, author, year));
        }
        public bool RemoveBook(Book book)
        {
            if (_books.Remove(book))
            {
                Console.WriteLine($"Книга \"{book.Title}\" удалена из списка.");
                return true;
            }
            Console.WriteLine("Книга не найдена в списке.");
            return false;
        }
        public bool RemoveBook(string title)
        {
            Book book = FindBook(title);
            if (book != null)
            {
                return RemoveBook(book);
            }
            return false;
        }
        public Book FindBook(string title)
        {
            return _books.Find(b => b.Title.Equals(title, StringComparison.OrdinalIgnoreCase));
        }
        public bool Contains(Book book)
        {
            return _books.Contains(book);
        }

        public bool Contains(string title)
        {
            return FindBook(title) != null;
        }
        public void MarkAsRead(string title)
        {
            Book book = FindBook(title);
            if (book != null)
            {
                book.IsRead = true;
                Console.WriteLine($"Книга \"{title}\" отмечена как прочитанная.");
            }
            else
            {
                Console.WriteLine("Книга не найдена.");
            }
        }
        public void ShowAllBooks()
        {
            if (_books.Count == 0)
            {
                Console.WriteLine("Список книг пуст.");
                return;
            }

            Console.WriteLine("\n=== Список всех книг ===");
            for (int i = 0; i < _books.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {_books[i]}");
            }
        }
        public void ShowUnreadBooks()
        {
            var unread = _books.FindAll(b => !b.IsRead);
            if (unread.Count == 0)
            {
                Console.WriteLine("Нет непрочитанных книг!");
                return;
            }

            Console.WriteLine("\n=== Непрочитанные книги ===");
            foreach (var book in unread)
            {
                Console.WriteLine($"- {book}");
            }
        }
        public static BookList operator +(BookList list, Book book)
        {
            list.AddBook(book);
            return list;
        }
        public static BookList operator -(BookList list, Book book)
        {
            list.RemoveBook(book);
            return list;
        }
        public static BookList operator +(BookList list1, BookList list2)
        {
            BookList result = new BookList();
            foreach (var book in list1._books)
                result.AddBook(book);
            foreach (var book in list2._books)
                result.AddBook(book);
            return result;
        }
    }
}
