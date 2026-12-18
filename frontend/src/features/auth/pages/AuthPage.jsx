import { useState } from 'react'
import { login, registerAccount } from '../authService.js'

function AuthPage({ onAuthenticated }) {
  const [isRegistering, setIsRegistering] = useState(false)
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')

  async function handleSubmit(event) {
    event.preventDefault()
    setError('')
    setSuccess('')
    setLoading(true)

    try {
      if (isRegistering) {
        await registerAccount({ email, password })
        setIsRegistering(false)
        setPassword('')
        setSuccess('Account created. Please sign in.')
        return
      }

      const result = await login({ email, password })
      onAuthenticated(result)
    } catch (requestError) {
      setError(requestError.message)
    } finally {
      setLoading(false)
    }
  }

  function toggleMode() {
    setIsRegistering((current) => !current)
    setError('')
    setSuccess('')
  }

  return (
    <main className="auth-screen">
      <section className="auth-card">
        <p className="eyebrow">MINI PROJECT MANAGER</p>
        <h1>{isRegistering ? 'Create account' : 'Welcome back'}</h1>
        <p className="subtitle">
          {isRegistering
            ? 'Create an account to manage your projects.'
            : 'Sign in to continue to your projects.'}
        </p>

        {error && <div className="error-banner">{error}</div>}
        {success && <div className="success-banner">{success}</div>}

        <form className="form-stack auth-form" onSubmit={handleSubmit}>
          <label>
            Email
            <input
              required
              type="email"
              maxLength="254"
              autoComplete="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
            />
          </label>
          <label>
            Password
            <input
              required
              type="password"
              minLength="8"
              maxLength="100"
              autoComplete={isRegistering ? 'new-password' : 'current-password'}
              value={password}
              onChange={(event) => setPassword(event.target.value)}
            />
          </label>
          <button className="primary-button" type="submit" disabled={loading}>
            {loading
              ? 'Please wait...'
              : isRegistering
                ? 'Create account'
                : 'Sign in'}
          </button>
        </form>

        <p className="auth-switch">
          {isRegistering ? 'Already have an account?' : 'New here?'}
          <button type="button" onClick={toggleMode}>
            {isRegistering ? 'Sign in' : 'Create account'}
          </button>
        </p>
      </section>
    </main>
  )
}

export default AuthPage
