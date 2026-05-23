import { useEffect, useRef, useState, useCallback } from 'react';
import L from 'leaflet';
import 'leaflet/dist/leaflet.css';
import { getParcels, getFarms, importParcels, assignFarmParcel } from '../api';
import { FaMap, FaArrowLeft, FaUpload, FaLink } from 'react-icons/fa';

import markerIcon2x from 'leaflet/dist/images/marker-icon-2x.png';
import markerIcon from 'leaflet/dist/images/marker-icon.png';
import markerShadow from 'leaflet/dist/images/marker-shadow.png';

delete L.Icon.Default.prototype._getIconUrl;
L.Icon.Default.mergeOptions({
  iconRetinaUrl: markerIcon2x,
  iconUrl: markerIcon,
  shadowUrl: markerShadow,
});

const DEFAULT_CENTER = [52.154, 20.965];
const DEFAULT_ZOOM = 14;

function ParcelMap({ auth, onBack }) {
  const mapContainerRef = useRef(null);
  const mapRef = useRef(null);
  const geoJsonLayerRef = useRef(null);
  const fileInputRef = useRef(null);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState(null);
  const [importing, setImporting] = useState(false);
  const [importMessage, setImportMessage] = useState(null);

  const [farms, setFarms] = useState([]);
  const [selectedParcel, setSelectedParcel] = useState(null);
  const [assignFarmId, setAssignFarmId] = useState('');
  const [cropType, setCropType] = useState('');
  const [assigning, setAssigning] = useState(false);
  const [assignMessage, setAssignMessage] = useState(null);

  const canImport = auth?.permissions?.CanAdd || auth?.role === 'Wlasciciel';

  const loadParcels = useCallback(async () => {
    setLoading(true);
    setError(null);
    try {
      const { data } = await getParcels();
      return data;
    } catch (err) {
      setError(err.response?.data?.message || 'Nie udało się pobrać działek z API.');
      return null;
    } finally {
      setLoading(false);
    }
  }, []);

  const renderParcels = useCallback((geojson) => {
    if (!mapRef.current || !geojson) return;

    if (geoJsonLayerRef.current) {
      geoJsonLayerRef.current.remove();
    }

    geoJsonLayerRef.current = L.geoJSON(geojson, {
      style: {
        color: '#2d6a4f',
        weight: 2,
        fillColor: '#52b788',
        fillOpacity: 0.45,
      },
      onEachFeature: (feature, layer) => {
        const props = feature.properties || {};
        const id = props.id ?? feature.id;
        const parcelNumber = props.parcelNumber ?? '—';
        const regionName = props.regionName ?? '—';
        const areaHa = props.areaHa != null ? Number(props.areaHa).toFixed(4) : '—';

        layer.bindPopup(
          `<div class="parcel-popup">` +
            `<strong>Działka ${parcelNumber}</strong><br/>` +
            `<span>Region: ${regionName}</span><br/>` +
            `<span>Powierzchnia: ${areaHa} ha</span>` +
          `</div>`
        );

        layer.on('click', () => {
          layer.openPopup();
          setSelectedParcel({ id, parcelNumber, regionName, areaHa });
          setAssignMessage(null);
        });
      },
    }).addTo(mapRef.current);

    const bounds = geoJsonLayerRef.current.getBounds();
    if (bounds.isValid()) {
      mapRef.current.fitBounds(bounds, { padding: [24, 24] });
    }
  }, []);

  const refreshMap = useCallback(async () => {
    const data = await loadParcels();
    if (data) renderParcels(data);
  }, [loadParcels, renderParcels]);

  useEffect(() => {
    if (!mapContainerRef.current || mapRef.current) return;

    mapRef.current = L.map(mapContainerRef.current).setView(DEFAULT_CENTER, DEFAULT_ZOOM);

    L.tileLayer('https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png', {
      attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>',
      maxZoom: 19,
    }).addTo(mapRef.current);

    return () => {
      mapRef.current?.remove();
      mapRef.current = null;
    };
  }, []);

  useEffect(() => {
    refreshMap();
  }, [refreshMap]);

  useEffect(() => {
    getFarms()
      .then(({ data }) => setFarms(data))
      .catch(() => setFarms([]));
  }, []);

  const handleImportClick = () => fileInputRef.current?.click();

  const handleFileChange = async (e) => {
    const file = e.target.files?.[0];
    if (!file) return;

    setImporting(true);
    setImportMessage(null);
    setError(null);

    try {
      const { data } = await importParcels(file);
      const msg = `Zaimportowano: ${data.importedCount}, pominięto: ${data.skippedCount}`;
      setImportMessage(
        data.errors?.length
          ? `${msg}. Ostrzeżenia: ${data.errors.slice(0, 3).join('; ')}`
          : msg
      );
      await refreshMap();
    } catch (err) {
      const errData = err.response?.data;
      const details = errData?.errors?.join?.('; ') || errData?.message || 'Import nie powiódł się.';
      setImportMessage(details);
    } finally {
      setImporting(false);
      e.target.value = '';
    }
  };

  const handleAssign = async (e) => {
    e.preventDefault();
    if (!selectedParcel?.id || !assignFarmId || !cropType.trim()) return;

    setAssigning(true);
    setAssignMessage(null);

    try {
      await assignFarmParcel({
        farmId: Number(assignFarmId),
        parcelId: selectedParcel.id,
        cropType: cropType.trim(),
      });
      setAssignMessage('Działka przypisana do gospodarstwa.');
      setCropType('');
    } catch (err) {
      setAssignMessage(err.response?.data?.message || 'Nie udało się przypisać działki.');
    } finally {
      setAssigning(false);
    }
  };

  return (
    <div className="parcel-map-page fade-in">
      <header className="parcel-map-header">
        <button type="button" className="btn-secondary" onClick={onBack}>
          <FaArrowLeft size={14} /> Inwentarz
        </button>
        <h2 style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
          <FaMap /> Mapa działek
        </h2>

        {canImport && (
          <>
            <button
              type="button"
              className="btn-primary"
              onClick={handleImportClick}
              disabled={importing}
              style={{ display: 'flex', alignItems: 'center', gap: '6px' }}
            >
              <FaUpload size={14} />
              {importing ? 'Importowanie…' : 'Import GeoJSON'}
            </button>
            <input
              ref={fileInputRef}
              type="file"
              accept=".json,.geojson"
              style={{ display: 'none' }}
              onChange={handleFileChange}
            />
          </>
        )}

        {loading && <span className="parcel-map-status">Ładowanie działek…</span>}
        {error && <span className="parcel-map-error">{error}</span>}
        {importMessage && (
          <span className={importMessage.includes('Zaimportowano') ? 'parcel-map-status' : 'parcel-map-error'}>
            {importMessage}
          </span>
        )}
      </header>

      <div className="parcel-map-body">
        <div ref={mapContainerRef} className="parcel-map-container" />

        <aside className="parcel-map-sidebar">
          <h3><FaLink size={14} /> Przypisanie działki</h3>

          {selectedParcel ? (
            <div className="parcel-selected-info">
              <p><strong>{selectedParcel.parcelNumber}</strong></p>
              <p>Region: {selectedParcel.regionName}</p>
              <p>Powierzchnia: {Number(selectedParcel.areaHa).toFixed(4)} ha</p>
              <p className="parcel-hint">Kliknij inną działkę na mapie, aby zmienić wybór.</p>
            </div>
          ) : (
            <p className="parcel-hint">Kliknij działkę na mapie, aby ją przypisać do gospodarstwa.</p>
          )}

          <form className="parcel-assign-form" onSubmit={handleAssign}>
            <label>
              Gospodarstwo
              <select
                value={assignFarmId}
                onChange={(e) => setAssignFarmId(e.target.value)}
                required
                disabled={!selectedParcel}
              >
                <option value="">— wybierz —</option>
                {farms.map((f) => (
                  <option key={f.id} value={f.id}>{f.name}</option>
                ))}
              </select>
            </label>

            <label>
              Uprawa
              <input
                type="text"
                placeholder="np. Pszenica ozima"
                value={cropType}
                onChange={(e) => setCropType(e.target.value)}
                required
                disabled={!selectedParcel}
                maxLength={100}
              />
            </label>

            <button
              type="submit"
              className="btn-primary"
              disabled={!selectedParcel || assigning}
              style={{ width: '100%' }}
            >
              {assigning ? 'Zapisywanie…' : 'Przypisz do gospodarstwa'}
            </button>

            {assignMessage && (
              <p className={assignMessage.includes('przypisana') ? 'parcel-assign-ok' : 'parcel-assign-err'}>
                {assignMessage}
              </p>
            )}
          </form>
        </aside>
      </div>
    </div>
  );
}

export default ParcelMap;
