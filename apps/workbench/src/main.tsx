import { StrictMode, useState } from 'react';
import { createRoot } from 'react-dom/client';
import './styles.css';

const demoClaim = {
  claimId: 'DEMO-001', driver: 'Alex Tan',
  policy: { number: 'POL-001', active: true, namedDrivers: ['Alex Tan'], excess: 300 },
  vehicleValue: 8000, repairEstimate: 1200, liabilityShare: 1, depreciation: 0,
  policeReport: 'synthetic-police-report',
};

type Evidence = { document: string; page?: string | null; photo?: string | null; quote?: string | null };
type Decision = {
  claimId: string;
  status: string;
  findings: { assessor: string; finding: { summary: string; severity: string }; evidence: Evidence[]; confidence: number; openQuestions: string[] }[];
  settlement: { payable: number; sources: { code: string; amount: number; source: Evidence }[] };
  recommendation: { summary: string; openQuestions: string[] };
};

function evidenceLabel(evidence: Evidence) {
  return [evidence.document, evidence.page && `page ${evidence.page}`, evidence.photo && `photo ${evidence.photo}`].filter(Boolean).join(' / ');
}

function App() {
  const [decision, setDecision] = useState<Decision | null>(null);
  const [error, setError] = useState('');
  const [loading, setLoading] = useState(false);

  async function assess() {
    setLoading(true);
    setError('');
    try {
      const response = await fetch('/api/assessments', {
        method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(demoClaim),
      });
      if (!response.ok) throw new Error(`Assessment failed (${response.status}).`);
      setDecision(await response.json() as Decision);
    } catch (failure) {
      setError(failure instanceof Error ? failure.message : 'The API could not be reached.');
    } finally {
      setLoading(false);
    }
  }

  return (
    <main>
      <header><span className="brand">DentDesk</span><span>Claims operations</span></header>
      <h1>Adjuster workbench</h1>
      <section aria-labelledby="claim-heading">
        <div className="section-heading"><div><h2 id="claim-heading">Claim DEMO-001</h2><p>Synthetic motor claim</p></div><button onClick={assess} disabled={loading}>{loading ? 'Assessing...' : 'Run assessment'}</button></div>
        {error && <p role="alert" className="error">{error} Check that the API is running and try again.</p>}
        {decision ? <>
          <div className="decision"><strong>{decision.status === 'ReadyForReview' ? 'Ready for review' : 'Human review required'}</strong><p>{decision.recommendation.summary}</p><p>Calculated payable: <strong>{new Intl.NumberFormat('en-SG', { style: 'currency', currency: 'SGD' }).format(decision.settlement.payable)}</strong></p>
            <p>Calculation sources: {decision.settlement.sources.map(source => `${source.code}: ${evidenceLabel(source.source)}`).join('; ')}</p>
            {decision.recommendation.openQuestions.length > 0 && <><h3>Open questions</h3><ul className="details">{decision.recommendation.openQuestions.map(question => <li key={question}>{question}</li>)}</ul></>}
          </div>
          <h3>Assessor findings</h3><ul>{decision.findings.map(item => <li key={item.assessor} className="finding"><div><strong>{item.assessor}</strong><p>{item.finding.summary}</p></div><div className="finding-details"><span>Confidence: {item.confidence === 0 ? 'Not assessed' : `${Math.round(item.confidence * 100)}%`}</span><span>Evidence: {item.evidence.length ? item.evidence.map(evidenceLabel).join('; ') : 'Not supplied'}</span>{item.openQuestions.length > 0 && <span>Questions: {item.openQuestions.join('; ')}</span>}</div></li>)}</ul>
        </> : <p>No assessment has been run.</p>}
      </section>
    </main>
  );
}

createRoot(document.getElementById('root')!).render(<StrictMode><App /></StrictMode>);
