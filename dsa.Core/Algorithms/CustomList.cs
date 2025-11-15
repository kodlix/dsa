
using System.Collections;

namespace dsa.core.Algorithms;

public class CustomList<T> : IEnumerable<T>
{
    private T[] _items;
    private int _size;
    private const int DefaultCapacity = 4;

    // --- Constructor ---
    public CustomList()
    {
        _items = new T[DefaultCapacity];
        _size = 0;
    }

    // --- Properties ---

    /// <summary>Gets the total number of elements in the list.</summary>
    public int Count
    {
        get { return _size; }
    }

    /// <summary>Gets or sets the element at the specified index.</summary>
    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= _size)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }
            return _items[index];
        }
        set
        {
            if (index < 0 || index >= _size)
            {
                throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
            }
            _items[index] = value;
        }
    }

    // --- Core Methods ---

    /// <summary>Adds an object to the end of the list, resizing if necessary.</summary>
    public void Add(T item)
    {
        // 1. Check if the underlying array needs to be resized
        if (_size == _items.Length)
        {
            Resize();
        }

        // 2. Add the item and increment the size
        _items[_size] = item;
        _size++;
    }

    /// <summary>Removes the element at the specified index.</summary>
    public void RemoveAt(int index)
    {
        if (index < 0 || index >= _size)
        {
            throw new ArgumentOutOfRangeException(nameof(index), "Index is out of range.");
        }

        _size--;
        
        // Shift all elements after the removed index one position to the left
        if (index < _size)
        {
            // Array.Copy(sourceArray, sourceIndex, destinationArray, destinationIndex, length)
            Array.Copy(_items, index + 1, _items, index, _size - index);
        }

        // Optional: Clear the reference at the end of the array to help garbage collection
        _items[_size] = default(T);
    }
    
    // --- Internal Dynamic Resizing Logic ---

    private void Resize()
    {
        // Double the capacity of the array
        int newCapacity = _items.Length == 0 ? DefaultCapacity : _items.Length * 2;
        
        // Create a new, larger array
        T[] newArray = new T[newCapacity];
        
        // Copy existing elements to the new array
        Array.Copy(_items, 0, newArray, 0, _size);
        
        // Replace the old array with the new array
        _items = newArray;
        
        // The time complexity for this operation is O(n).
        // However, since it doesn't happen on every Add, the amortized time complexity of Add remains O(1).
    }

    // --- Implementation for IEnumerable<T> (Allows use in foreach loops) ---

    public IEnumerator<T> GetEnumerator()
    {
        for (int i = 0; i < _size; i++)
        {
            yield return _items[i];
        }
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}