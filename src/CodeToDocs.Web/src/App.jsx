import { useState } from 'react'
import LandingPage from './pages/LandingPage'
import Dashboard from './pages/Dashboard'

function App() {
    const [page, setPage] = useState('landing')

    return (
        <div className="app">
            {page === 'landing' ? (
                <LandingPage onNavigate={setPage} />
            ) : (
                <Dashboard onNavigate={setPage} />
            )}
        </div>
    )
}

export default App
