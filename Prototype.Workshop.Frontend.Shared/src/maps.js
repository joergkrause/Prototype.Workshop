import L from 'leaflet';
import 'leaflet/dist/leaflet.css';

import marker2x from 'leaflet/dist/images/marker-icon-2x.png';
import marker from 'leaflet/dist/images/marker-icon.png';
import shadow from 'leaflet/dist/images/marker-shadow.png';

delete L.Icon.Default.prototype._getIconUrl;
L.Icon.Default.mergeOptions({
  iconRetinaUrl: marker2x,
  iconUrl: marker,
  shadowUrl: shadow
});

function initLeafletMap(elementId = 'map', options = {}) {
  const mapElement = document.getElementById(elementId);

  if (!mapElement) {
    return null;
  }

  if (mapElement._leaflet_id) {
    return null;
  }

  const center = options.center ?? [51.505, -0.09];
  const zoom = options.zoom ?? 13;

  const map = L.map(mapElement).setView(center, zoom);

  L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
    maxZoom: options.maxZoom ?? 19,
    attribution: '&copy; OpenStreetMap contributors'
  }).addTo(map);

  if (options.marker !== false) {
    L.marker(center).addTo(map).bindPopup(options.popupText ?? 'Hello Leaflet');
  }

  return map;
}

window.initLeafletMap = initLeafletMap;

document.addEventListener('DOMContentLoaded', () => {
  initLeafletMap();
});
