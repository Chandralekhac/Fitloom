export interface CreateDesignRequest {
  description: string
}

export interface Design {
  id: number
  description: string
  createdAtUtc: string
}
