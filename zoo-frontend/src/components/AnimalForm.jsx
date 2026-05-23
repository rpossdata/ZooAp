import { useState, useEffect, useCallback } from 'react';
import { createPortal } from 'react-dom';
import { FaPen, FaPlus, FaSave } from 'react-icons/fa';
import { createAnimal, updateAnimal } from '../api';

const CATEGORIES = ['Bydło', 'Trzoda chlewna', 'Drób', 'Sprzęt', 'Uprawy', 'Pasza', 'Środki ochrony', 'Nawóz', 'Inne'];
const UNITS = ['szt.', 'kg', 'l', 't', 'm', 'm²', 'ha', 'op.'];

export default function AnimalForm({ animalToEdit, onClose }) {
  const [formData, setFormData] = useState({
    name: '',
    category: 'Bydło',
    mass: '',
    quantity: '',
    unit: 'szt.',
    notes: ''
  });
  const [submitting, setSubmitting] = useState(false);

  useEffect(() => {
    if (animalToEdit) {
      setFormData({
        name: animalToEdit.name,
        category: animalToEdit.category,
        mass: animalToEdit.mass || '',
        quantity: animalToEdit.quantity || '',
        unit: animalToEdit.unit || 'szt.',
        notes: animalToEdit.notes || ''
      });
    }
  }, [animalToEdit]);

  const handleChange = useCallback((e) => {
    const { name, value } = e.target;
    setFormData(prev => ({ ...prev, [name]: value }));
  }, []);

  const handleSubmit = useCallback(async (e) => {
    e.preventDefault();
    setSubmitting(true);
    
    const payload = {
      ...formData,
      mass: parseFloat(formData.mass) || 0,
      quantity: parseInt(formData.quantity, 10) || 1,
    };
    
    try {
      if (animalToEdit) {
        await updateAnimal(animalToEdit.id, { ...payload, id: animalToEdit.id });
      } else {
        await createAnimal(payload);
      }
      onClose(true);
    } catch {
      alert('Błąd zapisu. Sprawdź czy API działa poprawnie.');
    } finally {
      setSubmitting(false);
    }
  }, [formData, animalToEdit, onClose]);

  return createPortal(
    <div className="modal-overlay slide-down">
      <div className="modal-content glass-panel">
        <h2 style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
          {animalToEdit ? <><FaPen size={24} /> Edytuj pozycję</> : <><FaPlus size={24} /> Dodaj pozycję do inwentarza</>}
        </h2>
        <form onSubmit={handleSubmit}>
          <div className="form-grid">
            <div className="form-group full">
              <label>Nazwa</label>
              <input type="text" name="name" value={formData.name} onChange={handleChange} placeholder="np. Krowa mleczna, Ciągnik..." required />
            </div>

            <div className="form-group">
              <label>Kategoria</label>
              <select name="category" value={formData.category} onChange={handleChange}>
                {CATEGORIES.map(c => <option key={c} value={c}>{c}</option>)}
              </select>
            </div>

            <div className="form-group">
              <label>Ilość</label>
              <input type="number" name="quantity" value={formData.quantity} onChange={handleChange} placeholder="np. 12" min="0" required />
            </div>

            <div className="form-group">
              <label>Jednostka</label>
              <select name="unit" value={formData.unit} onChange={handleChange}>
                {UNITS.map(u => <option key={u} value={u}>{u}</option>)}
              </select>
            </div>

            <div className="form-group">
              <label>Waga / Wartość (kg)</label>
              <input type="number" step="0.01" name="mass" value={formData.mass} onChange={handleChange} placeholder="np. 500 (opcjonalne)" min="0" />
            </div>

            <div className="form-group full">
              <label>Notatki (opcjonalne)</label>
              <textarea name="notes" value={formData.notes} onChange={handleChange} placeholder="Dodatkowe informacje o pozycji..." />
            </div>
          </div>

          <div className="form-actions">
            <button type="button" className="btn-text" onClick={() => onClose(false)}>Anuluj</button>
            <button type="submit" className="btn-primary" disabled={submitting} style={{ display: 'flex', alignItems: 'center', gap: '6px' }}>
              {submitting ? 'Zapisywanie...' : <><FaSave size={18} /> Zapisz</>}
            </button>
          </div>
        </form>
      </div>
    </div>,
    document.body
  );
}
