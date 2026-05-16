import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import './App.css';

function App() {
  return (
    <Router>
      <div className="min-h-screen bg-gray-100 dark:bg-gray-900 text-gray-900 dark:text-gray-100">
        <header className="p-4 bg-white dark:bg-gray-800 shadow">
          <h1 className="text-2xl font-bold">Expense Tracker</h1>
        </header>
        <main className="p-4">
          <Routes>
            <Route path="/" element={<div className="text-xl">Welcome to Expense Tracker!</div>} />
          </Routes>
        </main>
      </div>
    </Router>
  );
}

export default App;
