using System.Collections;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Reflection;

namespace WebGUI.Shared
{
    /// <summary>
    /// Ersätter WPF:s databindning: när en ViewModel (eller en ViewModel/samling den
    /// innehåller) ändras ritas alla vyer om. Prenumerationerna hittas via fält, inte
    /// egenskaper, så att inga getters med sidoeffekter (databasfrågor) anropas.
    /// </summary>
    public static class UiRefresh
    {
        public static event Action? Requested;

        private static readonly HashSet<object> _subscribed = new(ReferenceEqualityComparer.Instance);
        private static bool _pending;

        public static void Request()
        {
            if (_pending) return;
            _pending = true;
            _ = FireAsync();
        }

        // Samlar ihop många PropertyChanged i följd till en omritning
        private static async Task FireAsync()
        {
            await Task.Yield();
            _pending = false;
            Requested?.Invoke();
        }

        /// <summary>Prenumererar på ändringar i ViewModels som nås från rötterna.</summary>
        public static void Track(IEnumerable<object> roots)
        {
            var found = new HashSet<object>(ReferenceEqualityComparer.Instance);
            foreach (var root in roots)
            {
                Walk(root, 0, found);
            }

            foreach (var old in _subscribed.Where(o => !found.Contains(o)).ToList())
            {
                Unsubscribe(old);
                _subscribed.Remove(old);
            }
            foreach (var obj in found.Where(o => !_subscribed.Contains(o)).ToList())
            {
                Subscribe(obj);
                _subscribed.Add(obj);
            }
        }

        private const int MaxDepth = 4;

        private static void Walk(object? obj, int depth, HashSet<object> found)
        {
            if (obj == null || depth > MaxDepth) return;
            if (obj is string || obj.GetType().IsValueType) return;
            if (!(obj is INotifyPropertyChanged || obj is INotifyCollectionChanged)) return;
            if (!found.Add(obj)) return;

            if (obj is INotifyCollectionChanged && obj is IEnumerable items)
            {
                foreach (var item in items)
                {
                    Walk(item, depth + 1, found);
                }
                return;
            }

            // Bara egna ViewModels, inte entiteter eller ramverkstyper
            var ns = obj.GetType().Namespace ?? "";
            if (!ns.StartsWith("EmployeePresentation")) return;

            foreach (var field in FieldsOf(obj.GetType()))
            {
                object? value;
                try { value = field.GetValue(obj); } catch { continue; }
                Walk(value, depth + 1, found);
            }
        }

        // Reflection är dyrt i WebAssembly; fälten som kan leda till ViewModels slås upp en gång per typ
        private static readonly Dictionary<Type, FieldInfo[]> _fieldCache = new();

        private static FieldInfo[] FieldsOf(Type objType)
        {
            if (_fieldCache.TryGetValue(objType, out var cached)) return cached;

            var fields = new List<FieldInfo>();
            for (var type = objType; type != null && type != typeof(object); type = type.BaseType)
            {
                foreach (var field in type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly))
                {
                    var ft = field.FieldType;
                    if (ft.IsValueType || ft == typeof(string)) continue;
                    if (ft.IsArray || typeof(Delegate).IsAssignableFrom(ft)) continue;
                    fields.Add(field);
                }
            }
            return _fieldCache[objType] = fields.ToArray();
        }

        private static void Subscribe(object obj)
        {
            if (obj is INotifyPropertyChanged npc) npc.PropertyChanged += OnPropertyChanged;
            if (obj is INotifyCollectionChanged ncc) ncc.CollectionChanged += OnCollectionChanged;
        }

        private static void Unsubscribe(object obj)
        {
            if (obj is INotifyPropertyChanged npc) npc.PropertyChanged -= OnPropertyChanged;
            if (obj is INotifyCollectionChanged ncc) ncc.CollectionChanged -= OnCollectionChanged;
        }

        private static void OnPropertyChanged(object? sender, PropertyChangedEventArgs e) => Request();
        private static void OnCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => Request();
    }
}
