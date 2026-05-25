using System.Collections;

namespace PKIS_Lab2;

public class MagazineEnumerator : IEnumerator
{
    private ArrayList _articles;
    private ArrayList _editors;
    private int _index = -1;
    private List<Article> _filtered;

    public MagazineEnumerator(ArrayList articles, ArrayList editors)
    {
        _articles = articles;
        _editors = editors;
        _filtered = new List<Article>();
        foreach (Article a in _articles)
        {
            bool isEditor = false;
            foreach (Person e in _editors)
                if (a.Author == e) { isEditor = true; break; }
            if (!isEditor)
                _filtered.Add(a);
        }
    }

    public object Current => _filtered[_index];

    public bool MoveNext()
    {
        _index++;
        return _index < _filtered.Count;
    }

    public void Reset() => _index = -1;
}