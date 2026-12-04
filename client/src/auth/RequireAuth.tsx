import { Navigate, Outlet, useLocation } from 'react-router'
import { useAuth } from './authContext'

// Route guard - only for the UI!
// The API checks the session on every request anyway (RequireAuthorization)
export function RequireAuth() {
  const { user, loading, serverError } = useAuth()
  const location = useLocation()

  // Still waiting for GET /api/me
  // Without this a reload would bounce to /login for a moment
  if (loading) return <p className='status'>Loading...</p>

  // Server unreachable
  // We don't know whether there is a session, so we do not send anyone to /login
  // Reloading the page asks GET /api/me again
  if (serverError) {
    return (
      <p className="strip error" role="alert">
        <strong>Error</strong>
        Can't reach the server right now - your session is not affected.{' '}
        <button type="button" className='btn' onClick={() => window.location.reload()}>Try again</button>
      </p>
    )
  }

  // Remember where the user wanted to go, so login can send them back
  if (!user) return <Navigate to="/login" replace state={{ from: location.pathname }} />

  // Logged in: render the child route
  return <Outlet />
}