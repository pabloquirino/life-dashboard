// Chamadas à API. Em desenvolvimento, o Vite repassa /api para o back-end.
const baseUrl = '/api'

export async function getHealth(): Promise<boolean> {
  try {
    const response = await fetch(`${baseUrl}/health`)
    if (!response.ok) return false
    const body: { status?: string } = await response.json()
    return body.status === 'ok'
  } catch {
    return false
  }
}
