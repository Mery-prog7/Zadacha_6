using System;
using System.Collections.Generic;

// Делегат для компаратора
public delegate int PriorityQueueComparer<T>(T x, T y);

public class MyPriorityQueue<T>
{
    // Поля класса
    private T[] queue;                    // Массив для хранения элементов
    private int size;                     // Количество элементов в очереди
    private PriorityQueueComparer<T> comparator; // Компаратор для сравнения элементов

    // 1) Конструктор для создания пустой очереди с начальной ёмкостью 11
    public MyPriorityQueue()
    {
        queue = new T[11];
        size = 0;
        comparator = GetDefaultComparer();
    }

    // 2) Конструктор для создания очереди из массива
    public MyPriorityQueue(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a), "Массив не может быть null");

        queue = new T[Math.Max(a.Length, 11)];
        size = a.Length;
        comparator = GetDefaultComparer();

        // Копируем элементы массива
        Array.Copy(a, queue, a.Length);

        // Строим кучу из всех элементов
        BuildHeap();
    }

    // 3) Конструктор с указанной начальной ёмкостью
    public MyPriorityQueue(int initialCapacity)
    {
        if (initialCapacity < 1)
            throw new ArgumentException("Начальная ёмкость должна быть положительной", nameof(initialCapacity));

        queue = new T[initialCapacity];
        size = 0;
        comparator = GetDefaultComparer();
    }

    // 4) Конструктор с начальной ёмкостью и компаратором
    public MyPriorityQueue(int initialCapacity, PriorityQueueComparer<T> comparator)
    {
        if (initialCapacity < 1)
            throw new ArgumentException("Начальная ёмкость должна быть положительной", nameof(initialCapacity));

        queue = new T[initialCapacity];
        size = 0;
        this.comparator = comparator ?? GetDefaultComparer();
    }
    // Логика:
    // - Если пользователь передал свой компаратор (comparator != null) - используем его
    // - Если пользователь передал null - используем компаратор по умолчанию

    // 5) Конструктор копирования из другой очереди
    public MyPriorityQueue(MyPriorityQueue<T> c)
    {
        if (c == null)
            throw new ArgumentNullException(nameof(c), "Очередь не может быть null");

        queue = new T[c.queue.Length];
        size = c.size;
        comparator = c.comparator;

        // Копируем элементы из исходной очереди
        Array.Copy(c.queue, queue, size);
    }

    // 6) Метод для добавления элемента в очередь
    public void Add(T e)
    {
        // Проверяем, нужно ли увеличивать ёмкость (увеличиваем при полном заполнении)
        if (size >= queue.Length)
        {
            ResizeArray();
        }

        // Добавляем элемент в конец
        queue[size] = e;

        // Восстанавливаем свойства кучи (просеиваем вверх)
        SiftUp(size);

        size++;
    }

    // 7) Метод для добавления элементов из массива
    public void AddAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a), "Массив не может быть null");

        foreach (T item in a)
        {
            Add(item);
        }
    }

    // 8) Метод для удаления всех элементов
    public void Clear()
    {
        // Очищаем массив (для ссылочных типов помогает GC)
        Array.Clear(queue, 0, size);
        size = 0;
    }

    // 9) Метод для проверки наличия объекта в очереди
    public bool Contains(object o)
    {
        if (o == null)
        {
            for (int i = 0; i < size; i++)
            {
                if (queue[i] == null)
                    return true;
            }
        }
        else
        {
            for (int i = 0; i < size; i++)
            {
                if (o.Equals(queue[i]))
                    return true;
            }
        }
        return false;
    }

    // 10) Метод для проверки наличия всех объектов из массива
    public bool ContainsAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a), "Массив не может быть null");

        foreach (T item in a)
        {
            if (!Contains(item))
                return false;
        }
        return true;
    }

    // 11) Метод для проверки пустоты очереди
    public bool IsEmpty()
    {
        return size == 0;
    }

    // 12) Метод для удаления указанного объекта
    public bool Remove(T item)
    {
        for (int i = 0; i < size; i++)
        {
            if (EqualityComparer<T>.Default.Equals(queue[i], item))
            {
                RemoveAt(i);
                return true;
            }
        }
        return false;
    }

    // 13) Метод для удаления всех указанных объектов
    public bool RemoveAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a), "Массив не может быть null");

        bool modified = false;
        foreach (T item in a)
        {
            while (Remove(item))
            {
                modified = true;
            }
        }
        return modified;
    }

    // 14) Метод для оставления только указанных объектов
    public bool RetainAll(T[] a)
    {
        if (a == null)
            throw new ArgumentNullException(nameof(a), "Массив не может быть null");

        bool modified = false;
        for (int i = size - 1; i >= 0; i--)
        {
            if (!Array.Exists(a, x => EqualityComparer<T>.Default.Equals(x, queue[i])))
            {
                RemoveAt(i);
                modified = true;
            }
        }
        return modified;
    }

    // 15) Метод для получения размера очереди
    public int Size()
    {
        return size;
    }

    // 16) Метод для возвращения массива объектов
    public object[] ToArray()
    {
        object[] result = new object[size];
        Array.Copy(queue, 0, result, 0, size);
        return result;
    }

    // 17) Метод для возвращения типизированного массива
    public T[] ToArray(T[] a)
    {
        if (a == null)
        {
            T[] result = new T[size];
            Array.Copy(queue, result, size);
            return result;
        }

        if (a.Length < size)
        {
            T[] result = new T[size];
            Array.Copy(queue, result, size);
            return result;
        }

        Array.Copy(queue, a, size);
        if (a.Length > size)
        {
            a[size] = default(T);
        }
        return a;
    }

    // 18) Метод для возвращения элемента из головы без удаления
    public T Element()
    {
        if (size == 0)
            throw new InvalidOperationException("Очередь пуста");

        return queue[0];
    }

    // 19) Метод для попытки добавления элемента
    public bool Offer(T obj)
    {
        try
        {
            Add(obj);
            return true;
        }
        catch
        {
            return false;
        }
    }

    // 20) Метод для возврата элемента из головы без удаления (без исключения)
    public T Peek()
    {
        return size == 0 ? default(T) : queue[0];
    }

    // 21) Метод для удаления и возврата элемента из головы
    public T Poll()
    {
        if (size == 0)
            return default(T);

        T result = queue[0]; // Элемент из головы
        RemoveAt(0);         // Удаляем его
        return result;
    }

    // Вспомогательные методы

    // Увеличение размера массива согласно условиям задачи
    private void ResizeArray()
    {
        int newCapacity;
        if (queue.Length < 64)
        {
            newCapacity = queue.Length * 2; // Увеличиваем на 100%
        }
        else
        {
            newCapacity = queue.Length + (queue.Length / 2); // Увеличиваем на 50%
        }

        // Проверка на переполнение
        if (newCapacity < 0)
        {
            if (queue.Length == int.MaxValue)
                throw new OutOfMemoryException("Достигнут максимальный размер очереди");
            newCapacity = int.MaxValue;
        }

        T[] newQueue = new T[newCapacity];
        Array.Copy(queue, newQueue, size);
        queue = newQueue;
    }

    // Просеивание вверх (для добавления элемента)
    // Логика: comparator(x, y) < 0 означает x имеет ВЫСШИЙ приоритет чем y
    private void SiftUp(int index)
    {
        T value = queue[index];
        while (index > 0)
        {
            int parentIndex = (index - 1) / 2;
            T parent = queue[parentIndex];

            // Если текущий элемент имеет НИЖЕ или равный приоритет чем родитель - останавливаемся
            if (comparator(value, parent) >= 0)
                break;

            // Перемещаем родителя вниз (у родителя НИЖЕ приоритет)
            queue[index] = parent;
            index = parentIndex;
        }
        queue[index] = value;
    }

    // Просеивание вниз (для удаления элемента)
    private void SiftDown(int index)
    {
        T value = queue[index];
        int half = size / 2;

        while (index < half)
        {
            int childIndex = (index * 2) + 1;
            T child = queue[childIndex];
            int rightChildIndex = childIndex + 1;

            // Выбираем ребенка с НАИБОЛЕЕ ВЫСОКИМ приоритетом (наименьшее значение компаратора)
            if (rightChildIndex < size && comparator(queue[rightChildIndex], child) < 0)
            {
                childIndex = rightChildIndex;
                child = queue[childIndex];
            }

            // Если текущий элемент имеет ВЫШЕ или равный приоритет чем выбранный ребенок
            if (comparator(value, child) <= 0)
                break;

            // Перемещаем ребенка вверх (у ребенка ВЫШЕ приоритет)
            queue[index] = child;
            index = childIndex;
        }
        queue[index] = value;
    }

    // Построение кучи из всех элементов
    private void BuildHeap()
    {
        // Начинаем с последнего нелистового узла и идем к корню
        for (int i = (size / 2) - 1; i >= 0; i--)
        {
            SiftDown(i);
        }
    }

    // Удаление элемента по индексу
    private void RemoveAt(int index)
    {
        if (index < 0 || index >= size)
            throw new ArgumentOutOfRangeException(nameof(index));

        // Заменяем удаляемый элемент последним элементом
        queue[index] = queue[size - 1];
        queue[size - 1] = default(T);
        size--;

        // Восстанавливаем свойства кучи
        if (index < size)
        {
            // Пытаемся просеить в обе стороны
            SiftDown(index);
            // Если не изменилось после SiftDown, пробуем SiftUp
            if (index > 0 && comparator(queue[index], queue[(index - 1) / 2]) < 0)
            {
                SiftUp(index);
            }
        }
    }

    // Получение компаратора по умолчанию
    private PriorityQueueComparer<T> GetDefaultComparer()
    {
        return (x, y) =>
        {
            // Обработка null значений
            if (x == null && y == null) return 0;
            if (x == null) return -1;  // null считается меньшим
            if (y == null) return 1;   // не-null считается большим

            // Используем стандартный компаратор для типа T
            return Comparer<T>.Default.Compare(x, y);
        };
    }

    // Метод для вывода содержимого очереди (для тестирования)
    public void PrintQueue()
    {
        Console.Write("Очередь (размер {0}): ", size);
        for (int i = 0; i < size; i++)
        {
            Console.Write(queue[i] + " ");
        }
        Console.WriteLine();
        if (size > 0)
        {
            Console.WriteLine("Элемент с высшим приоритетом: " + queue[0]);
        }
    }
}

// Пример использования и тестирования
class Program
{
    static void Main()
    {
        Console.WriteLine("=== Тестирование очереди с приоритетами ===");

        // Тест 1: Очередь с числами (естественный порядок)
        Console.WriteLine("\n1. Очередь с числами:");
        MyPriorityQueue<int> intQueue = new MyPriorityQueue<int>();
        intQueue.Add(5);
        intQueue.Add(2);
        intQueue.Add(8);
        intQueue.Add(1);
        intQueue.Add(3);

        intQueue.PrintQueue();
        Console.WriteLine("Peek: " + intQueue.Peek());
        Console.WriteLine("Poll: " + intQueue.Poll());
        intQueue.PrintQueue();
        Console.WriteLine("Размер: " + intQueue.Size());
        Console.WriteLine("Пустая? " + intQueue.IsEmpty());

        // Тест 2: Очередь из массива
        Console.WriteLine("\n2. Очередь из массива:");
        int[] numbers = { 10, 3, 7, 1, 9, 4 };
        MyPriorityQueue<int> arrayQueue = new MyPriorityQueue<int>(numbers);
        arrayQueue.PrintQueue();

        // Тест 3: Удаление элементов
        Console.WriteLine("\n3. Тест удаления:");
        Console.WriteLine("Удален элемент 7: " + arrayQueue.Remove(7));
        arrayQueue.PrintQueue();
        Console.WriteLine("Удален элемент 99: " + arrayQueue.Remove(99));

        // Тест 4: Очередь со строками
        Console.WriteLine("\n4. Очередь со строками:");
        MyPriorityQueue<string> stringQueue = new MyPriorityQueue<string>();
        stringQueue.Add("яблоко");
        stringQueue.Add("банан");
        stringQueue.Add("апельсин");
        stringQueue.Add("вишня");

        stringQueue.PrintQueue();
        Console.WriteLine("Содержит 'банан': " + stringQueue.Contains("банан"));
        Console.WriteLine("Содержит 'груша': " + stringQueue.Contains("груша"));

        // Тест 5: Очередь с пользовательским компаратором (обратный порядок)
        Console.WriteLine("\n5. Очередь с обратным порядком:");
        PriorityQueueComparer<int> reverseComparer = (x, y) => y.CompareTo(x);
        MyPriorityQueue<int> reverseQueue = new MyPriorityQueue<int>(5, reverseComparer);
        reverseQueue.Add(5);
        reverseQueue.Add(2);
        reverseQueue.Add(8);
        reverseQueue.Add(1);
        reverseQueue.PrintQueue();

        Console.WriteLine("\nТестирование завершено!");
    }
}