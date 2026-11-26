import Link from "next/link";

export default function HomePage() {
  return (
    <section className="mx-auto max-w-5xl px-6 py-16">
      <div className="rounded-2xl bg-slate-900 px-8 py-16 text-center text-white shadow-lg">
        <p className="mb-3 text-sm uppercase tracking-[0.3em] text-cyan-300">Play smart</p>
        <h2 className="text-4xl font-extrabold md:text-6xl">Games</h2>
        <p className="mx-auto mt-5 max-w-xl text-slate-300">A small full-stack playground for Next.js, ASP.NET Core, SignalR and game AI.</p>
      </div>

      <div className="mt-8 grid items-center gap-8 rounded-2xl border border-cyan-100 bg-white p-8 shadow-sm md:grid-cols-[1fr_auto]">
        <div>
          <p className="text-sm font-semibold uppercase tracking-[0.2em] text-cyan-700">Featured game</p>
          <h3 className="mt-2 text-3xl font-bold text-slate-900">Tic-Tac-Toe</h3>
          <p className="mt-3 max-w-xl text-slate-600">Choose Player vs Player mode or challenge the Minimax AI. Pick X or O and start a new match.</p>
          <Link className="mt-6 inline-flex rounded-lg bg-cyan-700 px-5 py-3 font-semibold text-white transition hover:bg-cyan-600" href="/games">
            Play Tic-Tac-Toe
          </Link>
        </div>

        <div aria-label="Tic-Tac-Toe game preview" className="grid w-44 grid-cols-3 gap-2 rounded-xl bg-slate-100 p-3">
          {["X", "", "O", "", "X", "", "O", "", ""].map((cell, index) => (
            <div className="flex aspect-square items-center justify-center rounded-md border-2 border-cyan-200 bg-white text-2xl font-bold text-slate-800" key={index}>
              {cell}
            </div>
          ))}
        </div>
      </div>
    </section>
  );
}
