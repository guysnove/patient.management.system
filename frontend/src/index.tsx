// index.tsx — The very first file React runs.
// Its only job: take our <App /> component and "mount" it into the
// HTML page (specifically, the <div id="root"> in public/index.html).
// Think of this as plugging a lamp into a wall outlet — the lamp (App)
// doesn't work until you plug it in (ReactDOM.render).

import React from 'react';
import ReactDOM from 'react-dom/client';
import './index.css';       // Our Tailwind CSS styles
import App from './App';    // The main application component

// Find the <div id="root"> in index.html and render our app inside it.
const root = ReactDOM.createRoot(
  document.getElementById('root') as HTMLElement
);

root.render(
  <React.StrictMode>
    <App />
  </React.StrictMode>
);
