import { useEffect, useState } from 'react'
import { getCurrentUser, logout } from '../features/auth/authService.js'
import AuthPage from '../features/auth/pages/AuthPage.jsx'
import ProjectsPage from '../features/projects/pages/ProjectsPage.jsx'

function App() {
  const [isAuthenticated, setIsAuthenticated] = useState(null)

  useEffect(() => {
    let active = true

    getCurrentUser()
      .then(() => {
        if (active) setIsAuthenticated(true)
      })
      .catch(() => {
        if (active) setIsAuthenticated(false)
      })

    function handleExpiredToken() {
      setIsAuthenticated(false)
    }

    window.addEventListener('auth:expired', handleExpiredToken)
    return () => {
      active = false
      window.removeEventListener('auth:expired', handleExpiredToken)
    }
  }, [])

  function handleAuthenticated() {
    setIsAuthenticated(true)
  }

  async function handleLogout() {
    try {
      await logout()
    } finally {
      setIsAuthenticated(false)
    }
  }

  if (isAuthenticated === null) {
    return <main className="auth-screen"><p className="notice">Checking session...</p></main>
  }

  return isAuthenticated
    ? <ProjectsPage onLogout={handleLogout} />
    : <AuthPage onAuthenticated={handleAuthenticated} />
}

export default App
