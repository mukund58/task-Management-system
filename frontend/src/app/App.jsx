import { useEffect, useState } from 'react'
import AuthPage from '../features/auth/pages/AuthPage.jsx'
import ProjectsPage from '../features/projects/pages/ProjectsPage.jsx'

function App() {
  const [token, setToken] = useState(() => localStorage.getItem('accessToken') ?? '')

  useEffect(() => {
    function handleExpiredToken() {
      setToken('')
    }

    window.addEventListener('auth:expired', handleExpiredToken)
    return () => window.removeEventListener('auth:expired', handleExpiredToken)
  }, [])

  function handleAuthenticated(result) {
    localStorage.setItem('accessToken', result.token)
    setToken(result.token)
  }

  function handleLogout() {
    localStorage.removeItem('accessToken')
    setToken('')
  }

  return token ? (
    <ProjectsPage onLogout={handleLogout} />
  ) : (
    <AuthPage onAuthenticated={handleAuthenticated} />
  )
}

export default App
