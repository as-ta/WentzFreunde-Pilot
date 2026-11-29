using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

public class SortableBindingList<T> : BindingList<T>
{
    private bool isSorted;
    private List<T> originalList;
    private PropertyDescriptor? sortProperty;
    private ListSortDirection sortDirection;

    public SortableBindingList(IEnumerable<T> collection) : base(collection.ToList())
    {
        originalList = Items.ToList();
    }

    protected override bool SupportsSortingCore => true;
    protected override bool IsSortedCore => isSorted;
    protected override PropertyDescriptor? SortPropertyCore => sortProperty;
    protected override ListSortDirection SortDirectionCore => sortDirection;

    protected override void ApplySortCore(PropertyDescriptor prop, ListSortDirection direction)
    {
        // Erst vollständig sortieren. Ein Vergleichsfehler lässt die Liste unverändert.
        var sorted = Sortiere(Items, prop, direction);
        sortProperty = prop;
        sortDirection = direction;
        isSorted = true;
        OrdneNeu(sorted);
    }

    protected override void RemoveSortCore()
    {
        isSorted = false;
        sortProperty = null;
        OrdneNeu(originalList);
    }

    private static List<T> Sortiere(IEnumerable<T> items, PropertyDescriptor prop, ListSortDirection direction) =>
        direction == ListSortDirection.Ascending
            ? items.OrderBy(x => prop.GetValue(x)).ToList()
            : items.OrderByDescending(x => prop.GetValue(x)).ToList();

    private void OrdneNeu(IList<T> sortiert)
    {
        // Nur Referenzen umordnen: kein Löschen, Einfügen oder Ändern der Datensätze.
        for (int i = 0; i < sortiert.Count; i++)
            Items[i] = sortiert[i];
        ResetBindings();
    }

    /// <summary>Ersetzt eine Tabellenansicht mit einer einzigen Änderungsmeldung.</summary>
    public void ErsetzeInhalt(IEnumerable<T> collection)
    {
        var original = collection.ToList();
        var ansicht = isSorted && sortProperty != null
            ? Sortiere(original, sortProperty, sortDirection)
            : original;
        bool melden = RaiseListChangedEvents;
        RaiseListChangedEvents = false;
        try
        {
            base.ClearItems();
            foreach (var item in ansicht)
                base.InsertItem(Count, item);
            originalList = original;
        }
        finally
        {
            RaiseListChangedEvents = melden;
        }
        if (melden) ResetBindings();
    }

    protected override void InsertItem(int index, T item)
    {
        base.InsertItem(index, item);
        if (isSorted) originalList.Add(item);
        else originalList.Insert(index, item);
    }

    protected override void RemoveItem(int index)
    {
        var item = Items[index];
        base.RemoveItem(index);
        originalList.Remove(item);
    }

    protected override void SetItem(int index, T item)
    {
        int originalIndex = originalList.IndexOf(Items[index]);
        base.SetItem(index, item);
        if (originalIndex >= 0) originalList[originalIndex] = item;
    }

    protected override void ClearItems()
    {
        base.ClearItems();
        originalList.Clear();
        isSorted = false;
        sortProperty = null;
    }
}
