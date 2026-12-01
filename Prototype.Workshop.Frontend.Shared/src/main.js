// import L from 'leaflet';
// import 'leaflet/dist/leaflet.css';

// // Fix default marker icons when bundled
// import marker2x from 'leaflet/dist/images/marker-icon-2x.png';
// import marker from 'leaflet/dist/images/marker-icon.png';
// import shadow from 'leaflet/dist/images/marker-shadow.png';

// delete L.Icon.Default.prototype._getIconUrl;
// L.Icon.Default.mergeOptions({
//   iconRetinaUrl: marker2x,
//   iconUrl: marker,
//   shadowUrl: shadow
// });

// // Example map init (ensure <div id="map"></div> exists)
// const map = L.map('map').setView([51.505, -0.09], 13);

// L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
//   maxZoom: 19,
//   attribution: '&copy; OpenStreetMap contributors'
// }).addTo(map);

// L.marker([51.505, -0.09]).addTo(map).bindPopup('Hello Leaflet');

function AlertTest() {
  alert("Test alert");
}